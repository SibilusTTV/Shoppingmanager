namespace Domain.ShoppingList;

public class Store
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string Name { get; set; } = "";
}