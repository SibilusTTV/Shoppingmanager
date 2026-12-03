
using System.Security.Claims;
using System.Text;
using Domain.Household;
using Domain.MasterData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailSender<ApplicationUser> _emailSender;
    private readonly Config _configuration;
    
    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailSender<ApplicationUser> emailSender,
        IOptions<Config> options)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
        _configuration = options.Value;
    }
    
    //TODO: Add Register Token and check for validity
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterProps props)
    {
        if (!_configuration.AllowRegistration)
            return StatusCode(StatusCodes.Status403Forbidden, "Registration is disabled.");
        
        var user = new ApplicationUser()
        {
            Displayname = props.UserName.Trim(),
            OidcEnabled = false,
            UserName = props.UserName.Trim(),
            Email = props.Email.Trim()
        };

        var result = await _userManager.CreateAsync(user, props.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            
            return ValidationProblem(ModelState);
        }

        // Generate an Identity email-confirmation token.
        var token =
            await _userManager.GenerateEmailConfirmationTokenAsync(user);

        // Make it safe to transport in a URL.
        var code = WebEncoders.Base64UrlEncode(
            Encoding.UTF8.GetBytes(token));

        // This should be your Angular app's URL, stored in configuration.
        var frontendUrl = _configuration.FrontendBaseUrl;

        var confirmationUrl = QueryHelpers.AddQueryString(
            $"{frontendUrl}/confirm-email",
            new Dictionary<string, string?>
            {
                ["userId"] = user.Id,
                ["code"] = code
            });

        await _emailSender.SendConfirmationLinkAsync(
            user,
            user.Email!,
            confirmationUrl);

        return Accepted(new
        {
            message = "Check your email for a confirmation link."
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginProps request)
    {
        if (!_configuration.AllowLogin)
            return StatusCode(StatusCodes.Status403Forbidden, "Login is disabled.");
        
        var identifier = request.UserNameOrEmail.Trim();

        var user = await _userManager.FindByNameAsync(identifier) ?? await _userManager.FindByEmailAsync(identifier);

        if (user is null || user.OidcEnabled)
            return Unauthorized();

        var result = await _signInManager.PasswordSignInAsync(
            user,
            request.Password,
            isPersistent: request.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
            return NoContent();

        if (result.RequiresTwoFactor)
            return Unauthorized(new { code = "two_factor_required" });

        // Includes failed credentials, locked out, or not allowed
        // (for example, if confirmed email is required).
        return Unauthorized();
    }

    [AllowAnonymous]
    [HttpGet("has-login")]
    public bool HasLogin()
    {
        return _configuration.AllowLogin;
    }

    [AllowAnonymous]
    [HttpGet("has-registration")]
    public bool HasRegistration()
    {
        return _configuration.AllowRegistration;
    }

    [AllowAnonymous]
    [HttpGet("has-oidc")]
    public bool HasOidc()
    {
        return !string.IsNullOrWhiteSpace(_configuration.Authority) && !string.IsNullOrWhiteSpace(_configuration.ClientId) && !string.IsNullOrWhiteSpace(_configuration.ClientSecret);
    }
    
    [AllowAnonymous]
    [HttpGet("oidc")]
    public IActionResult StartOidc([FromQuery] string? returnUrl = null)
    {
        if (string.IsNullOrEmpty(_configuration.Authority) && string.IsNullOrEmpty(_configuration.ClientId) && string.IsNullOrEmpty(_configuration.ClientSecret))
            return StatusCode(StatusCodes.Status403Forbidden, "OIDC is disabled.");
        
        var safeReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : _configuration.FrontendBaseUrl;

        var callbackUrl = Url.Action(
            nameof(OidcCallback),
            "Auth",
            new { returnUrl = safeReturnUrl })!;

        var properties = _signInManager.ConfigureExternalAuthenticationProperties(
            "oidc",
            callbackUrl);

        return Challenge(properties, "oidc");
    }

    [AllowAnonymous]
    [HttpGet("oidc-callback")]
    public async Task<IActionResult> OidcCallback([FromQuery] string? returnUrl = null)
    {
        if (string.IsNullOrEmpty(_configuration.Authority) && string.IsNullOrEmpty(_configuration.ClientId) && string.IsNullOrEmpty(_configuration.ClientSecret))
            return StatusCode(StatusCodes.Status403Forbidden, "OIDC is disabled.");
        
        var redirectUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : _configuration.FrontendBaseUrl;
        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info is null)
            return BadRequest("External login information was not available.");

        // Sign in if this OIDC identity is already linked to an app user.
        var signIn = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider,
            info.ProviderKey,
            isPersistent: false);

        if (signIn.Succeeded)
            return Redirect(redirectUrl);

        if (signIn.IsLockedOut || signIn.IsNotAllowed)
            return Forbid();

        // Don't create a duplicate user if this provider login is already linked.
        if (await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey) is not null)
            return Forbid();

        var email =
            info.Principal.FindFirstValue(ClaimTypes.Email) ??
            info.Principal.FindFirstValue("email");

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest("The identity provider did not provide an email address.");

        // Don't silently link an OIDC identity to an existing account just because
        // the email addresses match. Require the user to sign in and link accounts.
        if (await _userManager.FindByEmailAsync(email) is not null)
            return Conflict("An account with this email already exists. Sign in to it to link this provider.");

        var emailVerified = string.Equals(
            info.Principal.FindFirstValue("email_verified"),
            "true",
            StringComparison.OrdinalIgnoreCase);
        
        var displayName =
            info.Principal.FindFirst("name")?.Value ??
            info.Principal.FindFirst(ClaimTypes.Name)?.Value ??
            info.Principal.FindFirst("preferred_username")?.Value ??
            email;
        
        var user = new ApplicationUser
        {
            Displayname = displayName,
            OidcEnabled = true,
            UserName = $"oidc-{Guid.NewGuid():N}",
            Email = email,
            EmailConfirmed = emailVerified
        };

        var createResult = await _userManager.CreateAsync(user);
        if (!createResult.Succeeded)
            return BadRequest(createResult.Errors);

        var linkResult = await _userManager.AddLoginAsync(user, info);
        if (!linkResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return BadRequest(linkResult.Errors);
        }

        if (!user.EmailConfirmed)
        {
            // Send your normal email-confirmation message here.
            // Don't sign the user in yet if your app requires confirmed email.
            return Accepted(new { message = "Confirm your email to finish creating your account." });
        }

        await _signInManager.SignInAsync(
            user,
            isPersistent: false,
            authenticationMethod: info.LoginProvider);

        return Redirect(redirectUrl);
    }

    [Authorize]
    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok();
    }
}