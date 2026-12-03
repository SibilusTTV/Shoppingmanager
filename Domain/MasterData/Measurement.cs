namespace Domain.MasterData;

public class Measurement
{
    public string Id { get; set; } = Guid.NewGuid().ToString().ToLower();
    public string Name { get; set; } = "";
}