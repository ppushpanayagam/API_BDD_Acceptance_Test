using System.Text.Json;

namespace API_BDD_Acceptance_Test.Utils;

public static class AuthHelper
{
    private static readonly AuthTokens Tokens = LoadToken();

    private static AuthTokens LoadToken()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures",
            "AuthTokens.json");
    var json = File.ReadAllText(path);
    
    return JsonSerializer.Deserialize<AuthTokens>(
            json, 
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })
        ?? throw new InvalidOperationException("Unable to load AuthTokens.json");
    }
    
    
    public static string GetToken(string tokenType)
    {
        return tokenType.ToLowerInvariant() switch
        {
            "invalid" => Tokens.InvalidToken ?? throw new InvalidOperationException("Invalid Token not found"),
            "empty" => string.Empty ?? throw new InvalidOperationException("Empty Token not found"),
            "expired" => Tokens.ExpiredToken ?? throw new InvalidOperationException("Expired Token not found"),
            _=> throw new ArgumentException($"Invalid token type: {tokenType}")
        };
    }
}

public class AuthTokens
{
    public string? InvalidToken { get; set; } = string.Empty;
    public string? ExpiredToken { get; set; } = string.Empty;
    public string? EmptyToken { get; set; } = string.Empty;
}