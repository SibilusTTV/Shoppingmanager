using System.Net;
using Domain.Household;

namespace Application.IRepository;

public interface IHouseholdRepository
{
    public Household? Get(string id);
    public Household[] GetAll();
    public Household[] GetHouseholdsForUser(string userId);
    public HttpStatusCode AddToHousehold(string householdId, HouseholdMembership membership);
    public HttpStatusCode RemoveFromHousehold(string householdId, string userId);
    public HttpStatusCode Create(string name);
    public HttpStatusCode Update(Household household);
    public HttpStatusCode Delete(string householdId);
}