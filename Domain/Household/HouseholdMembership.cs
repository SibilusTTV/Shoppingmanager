namespace Domain.Household;

public class HouseholdMembership
{
    public string HouseholdId { get; set; } = "";

    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public HouseholdRole Role { get; set; } = HouseholdRole.Member;
}