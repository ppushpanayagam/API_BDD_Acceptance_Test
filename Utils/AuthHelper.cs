using System.Text.Json;

namespace API_BDD_Acceptance_Test.Utils;

public static class AuthHelper
{
    private static readonly AuthTokens Tokens = 
        JsonSerializer.Deserialize<AuthTokens>(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, 
                "fixtures",
                "AuthTokens.json")))
        ?? throw new InvalidOperationException("Unable to load AuthTokens.json");
    
    public static string GetToken(string tokenType)
    {
        return tokenType.ToLower() switch
        {
            "invalid" => Tokens.InvalidToken,
            "empty" => Tokens.EmptyToken,
            "expired" => Tokens.ExpiredToken,
            _=> throw new ArgumentException($"Invalid token type: {tokenType}")
        };
    }
}

public class AuthTokens
{
    public string? InvalidToken { get; set; }
    public string? ExpiredToken { get; set; }
    public string? EmptyToken { get; set; }
}