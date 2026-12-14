namespace API_BDD_Acceptance_Test.Core.Configuration;

public sealed class AppSettings
{
    public string? BaseUrl { get; set; }
    public int Timeout { get; set; } = 30;
}