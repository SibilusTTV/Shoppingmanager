using System.Net;
using Domain.Household;

namespace Application.IService;

public interface IUserService
{
    public Task<string> GetDisplaynameByUsername(string username);
    public Task<ApplicationUser?> FindByNameAsync(string userName);
    public Task<ApplicationUser?> FindByIdAsync(string id);
    public Task<HttpStatusCode> InvalidateSession(string userId);
}