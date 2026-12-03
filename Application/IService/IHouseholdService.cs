using System.Net;
using System.Security.Claims;
using Domain.Household;

namespace Application.IService;

public interface IHouseholdService
{
    public Household? Get(string id, string requesterName);
    public Household[] GetAll();
    public Household[] GetHouseholdsForUser(string userName);
    public HttpStatusCode AddToHousehold(string householdId, string userId, string requesterName, bool isAdmin,
        HouseholdRole role);
    public HttpStatusCode RemoveFromHousehold(string householdId, string userId, string requesterName, bool isAdmin);
    public HttpStatusCode Create(string name);
    public HttpStatusCode Update(Household household, string requesterName, bool isAdmin);
    public HttpStatusCode Delete(string householdId, string requesterName, bool isAdmin);
    public bool IsMember(string householdId, string requesterName);
    public bool IsMod(string householdId, string requesterName);
}