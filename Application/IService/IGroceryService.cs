using System.Net;
using Domain.Household;

namespace Application.IService;

public interface IGroceryService
{
    public Grocery? Get(string id, string requesterName);
    public Grocery[] GetAllByGroceryListId(string groceryListId, string requesterName);
    public Grocery[] GetAllByHouseholdId(string householdId, string requesterName);
    public HttpStatusCode Create(Grocery grocery,
        string requesterName);
    public HttpStatusCode Update(Grocery product, string requesterName);
    public HttpStatusCode Delete(string id, string requesterName);
}