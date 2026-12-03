namespace Domain.MasterData;

public sealed class LoginProps
{
    public required string UserNameOrEmail { get; init; }
    public required string Password { get; init; }
    public bool RememberMe { get; init; }
}