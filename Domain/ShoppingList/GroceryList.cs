namespace Domain.ShoppingList;

public class GroceryList
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string HouseholdId { get; set; } = "";
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public double ListPrice { get; set; }
    public List<ListItem> ListItems { get; set; } = [];
}