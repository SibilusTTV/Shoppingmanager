using Domain.MasterData;

namespace Domain.Household;

public class Grocery
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string HouseholdId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public double LastQuantity { get; set; } = 0.0;
    public List<Product> Products { get; set; } = [];
}