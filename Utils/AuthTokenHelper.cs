namespace API_BDD_Acceptance_Test.Utils;

public static class AuthTokenHelper
{
    public static string GetToken(string tokenType)
    {
        return tokenType.ToLower() switch
        {
            "invalid" => "invalid-token",
            "empty" => string.Empty,
            "expired" => "expired-token",
            _=> throw new ArgumentException($"Invalid token type: {tokenType}")
        };
    }
}