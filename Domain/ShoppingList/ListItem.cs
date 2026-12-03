
using Domain.Household;

namespace Domain.ShoppingList;

public class ListItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string GroceryListId { get; set; } = "";
    public bool Checked { get; set; }
    public string StoreId { get; set; } = "";
    public Store? ItemStore { get; set; }
    public string Description { get; set; } = "";
    public string GroceryId {get; set;} = "";
    public Grocery? Grocery { get; set; }
    public string ProductId { get; set; } = "";
    public Product? Product { get; set; }
    public double Quantity { get; set; }
}