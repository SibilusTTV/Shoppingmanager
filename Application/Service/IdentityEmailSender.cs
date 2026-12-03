using System.Text.Encodings.Web;
using Application.IService;
using Domain.Household;
using Microsoft.AspNetCore.Identity;

namespace Application.Service;

public class IdentityEmailSender(IMailService mail)
    : IEmailSender<ApplicationUser>
{
    public Task SendConfirmationLinkAsync(
        ApplicationUser applicationUser, string email, string confirmationLink)
    {
        var safeLink = HtmlEncoder.Default.Encode(confirmationLink);

        var html = $"""
                    <p>Confirm your account by clicking the link below:</p>
                    <p><a href="{safeLink}">Confirm email</a></p>
                    """;

        return mail.SendAsync(email, "Confirm your account", html);
    }

    public Task SendPasswordResetCodeAsync(
        ApplicationUser applicationUser, string email, string resetCode)
    {
        var safeCode = HtmlEncoder.Default.Encode(resetCode);

        var html = $"""
                    <p>Use this code to reset your password:</p>
                    <p><strong>{safeCode}</strong></p>
                    """;

        return mail.SendAsync(email, "Reset your password", html);
    }

    // Used by Identity UI flows; MapIdentityApi's recovery flow sends a code.
    public Task SendPasswordResetLinkAsync(
        ApplicationUser applicationUser, string email, string resetLink)
    {
        var safeLink = HtmlEncoder.Default.Encode(resetLink);

        var html = $"""
                    <p>Reset your password by clicking the link below:</p>
                    <p><a href="{safeLink}">Reset password</a></p>
                    """;

        return mail.SendAsync(email, "Reset your password", html);
    }
}