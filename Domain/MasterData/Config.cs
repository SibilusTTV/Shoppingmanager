namespace Domain.MasterData;

public class Config
{    
    public string SiteName { get; set; } = "";
    public string FrontendBaseUrl { get; set; } = "";
    public bool AllowRegistration { get; set; } = false;
    public bool AllowLogin { get; set; } = false;
    public int Port { get; set; } = 0;
    public string AdminEmail { get; set; } = "";
    public string Authority  { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
}