using System.ComponentModel.DataAnnotations;

namespace Domain.MasterData;

public sealed class RegisterProps
{
    [Required]
    [StringLength(256, MinimumLength = 3)]
    public string UserName { get; init; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; init; } = "";

    [Required]
    public string Password { get; init; } = "";
}