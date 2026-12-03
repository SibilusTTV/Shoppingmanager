using Application.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
    private readonly IUserService _userService;

    public UserController(ILogger<UserController> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }
    
    [HttpGet]
    public string GetName()
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated == null) return "";
        
        return _userService.GetDisplaynameByUsername(user.Identity?.Name ?? "").GetAwaiter().GetResult();
    }

    [HttpGet]
    public bool IsAdmin()
    {
        var user = HttpContext.User;
        return user.IsInRole("Admin");
    }
}