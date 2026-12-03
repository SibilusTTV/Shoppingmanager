
using Microsoft.AspNetCore.Identity;

namespace Domain.Household;

public class ApplicationUser : IdentityUser
{
    public string Displayname { get; set; } = "";
    public bool OidcEnabled { get; set; } = false;
}