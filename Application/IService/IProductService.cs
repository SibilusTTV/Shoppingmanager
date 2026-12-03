using System.Net;
using Domain.Household;

namespace Application.IService;

public interface IProductService
{
    public Product? Get(string id, string householdId, string requesterName);
    public Product[] GetAllByGroceryListId(string groceryListId, string groceryId, string requesterName);
    public HttpStatusCode Create(Product product, string householdId, string requesterName);
    public HttpStatusCode Update(Product product, string householdId, string requesterName);
    public HttpStatusCode Delete(string id, string householdId, string requesterName);
}