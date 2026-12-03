using Domain.MasterData;
using Domain.ShoppingList;

namespace Domain.Household;

public class Household
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<HouseholdMembership> Memberships { get; set; } = [];
    public List<GroceryList> GroceryLists { get; set; } = [];
    public List<Grocery> Groceries { get; set; } = [];
}