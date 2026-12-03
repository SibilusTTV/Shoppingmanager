using System.Net;
using Application.IRepository;
using Application.IService;
using Domain.Household;

namespace Application.Service;

public class HouseholdService : IHouseholdService
{
    private readonly IHouseholdRepository _householdRepository;
    private readonly IUserService _userService;

    public HouseholdService(IHouseholdRepository householdRepository, IUserService userService)
    {
        _householdRepository = householdRepository;
        _userService = userService;
    }

    public Household? Get(string id, string requesterName)
    {
        var household = _householdRepository.Get(id);
        if (household != null && IsMember(household.Id, requesterName)) return household;
        
        return null;
    }

    public Household[] GetAll()
    {
        return _householdRepository.GetAll();
    }

    public Household[] GetHouseholdsForUser(string userName)
    {
        var requester = _userService.FindByNameAsync(userName).GetAwaiter().GetResult();
        if (requester == null) return [];

        return _householdRepository.GetHouseholdsForUser(requester.Id);
    }

    public HttpStatusCode AddToHousehold(string householdId, string userId, string requesterName, bool isAdmin, HouseholdRole role)
    {
        var household = _householdRepository.Get(householdId);
        if (household == null) return HttpStatusCode.NotFound;

        if (!isAdmin && !IsMod(household.Id, requesterName)) return HttpStatusCode.Forbidden;

        if (household.Memberships.Any(m => m.User.Id == userId)) return HttpStatusCode.BadRequest;
        
        var membership = new HouseholdMembership()
        {
            UserId = userId,
            HouseholdId = householdId,
            Role = role
        };
        
        return _householdRepository.AddToHousehold(householdId, membership);
    }

    public HttpStatusCode RemoveFromHousehold(string householdId, string userId, string requesterName, bool isAdmin)
    {
        var household = _householdRepository.Get(householdId);
        if (household == null) return HttpStatusCode.NotFound;

        if (!isAdmin)
        {
            var requester = _userService.FindByNameAsync(requesterName).GetAwaiter().GetResult();
            if (requester == null) return HttpStatusCode.Forbidden;
            
            var member = household.Memberships.FirstOrDefault(m => m.UserId == requester.Id && m.Role == HouseholdRole.Moderator);
            if (member == null) return HttpStatusCode.Forbidden;
        }
        
        return _householdRepository.RemoveFromHousehold(householdId, userId);
    }
    
    public HttpStatusCode Create(string name)
    {
        return _householdRepository.Create(name);
    }


    public HttpStatusCode Update(Household household, string requesterName, bool isAdmin)
    {
        if (!isAdmin && !IsMod(household.Id, requesterName)) return HttpStatusCode.Forbidden;
        
        return _householdRepository.Update(household);
    }

    public HttpStatusCode Delete(string householdId, string requesterName, bool isAdmin)
    {
        var household = _householdRepository.Get(householdId);
        if (household == null) return HttpStatusCode.NotFound;

        if (!isAdmin && !IsMod(householdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _householdRepository.Delete(householdId);
    }

    public bool IsMember(string householdId, string requesterName)
    {
        var requester = _userService.FindByNameAsync(requesterName).GetAwaiter().GetResult();
        if (requester == null) return false;
        
        var household = _householdRepository.Get(householdId);
        if (household == null) return false;
        if (household.Memberships.All(m => m.UserId != requester.Id)) return false;

        return true;
    }

    public bool IsMod(string householdId, string requesterName)
    {
        var requester = _userService.FindByNameAsync(requesterName).GetAwaiter().GetResult();
        if (requester == null) return false;
        
        var household = _householdRepository.Get(householdId);
        if (household == null) return false;
        if (household.Memberships.All(m => m.UserId != requester.Id && m.Role == HouseholdRole.Moderator)) return false;

        return true;
    }
}