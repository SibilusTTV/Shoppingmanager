using System.Net;
using Domain.ShoppingList;

namespace Application.IService;

public interface IGroceryListService
{
    public GroceryList? Get(string id, string requesterName);
    public HttpStatusCode Create(string name, string householdId, string requesterName);
    public HttpStatusCode Update(GroceryList groceryList, string requesterName);
    public HttpStatusCode Delete(string id, string requesterName);
    public HttpStatusCode AddListItem(ListItem listItem, string requesterName);
    public HttpStatusCode UpdateListItem(ListItem listItem, string requesterName);
    public HttpStatusCode RemoveListItem(string id, string groceryListId, string requesterName);
}