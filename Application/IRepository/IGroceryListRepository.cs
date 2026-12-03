using System.Net;
using Domain.ShoppingList;

namespace Application.IRepository;

public interface IGroceryListRepository
{
    public GroceryList? Get(string id);
    public HttpStatusCode Create(string name, string householdId);
    public HttpStatusCode Update(GroceryList groceryList);
    public HttpStatusCode Delete(string id);
    public HttpStatusCode AddListItem(ListItem listItem);
    public HttpStatusCode UpdateListItem(ListItem listItem);
    public HttpStatusCode RemoveListItem(string id, string groceryListId);
}