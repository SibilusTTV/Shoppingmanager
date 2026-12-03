using Domain.MasterData;

namespace Domain.Household;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string GroceryId { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> ShoppingListNames { get; set; } = [];
    public double Price { get; set; } = 0.0;
    public string MeasurementId { get; set; } = "";
    public Measurement? Measurement { get; set; }
}