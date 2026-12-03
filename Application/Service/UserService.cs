using System.Net;
using Application.IService;
using Domain.Household;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Application.Service;

public class UserService : IUserService
{
    private readonly ILogger<UserService> _logger;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(ILogger<UserService> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        var serverScope = scopeFactory.CreateScope();
        _userManager = serverScope.ServiceProvider.GetService<UserManager<ApplicationUser>>() ?? throw new NullReferenceException();
    }

    public async Task<string> GetDisplaynameByUsername(string username)
    {
        var user = await _userManager.FindByNameAsync(username);
        return user?.Displayname ?? "";
    }

    public async Task<ApplicationUser?> FindByNameAsync(string userName)
    {
        return await _userManager.FindByNameAsync(userName);
    }

    public async Task<ApplicationUser?> FindByIdAsync(string id)
    {
        return await _userManager.FindByIdAsync(id);
    }
    
    public async Task<HttpStatusCode> InvalidateSession(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is not null)
        {
            await _userManager.UpdateSecurityStampAsync(user);
            return HttpStatusCode.OK;
        }

        return HttpStatusCode.NotFound;
    }
}