namespace API_BDD_Acceptance_Test.Models.Auth
{
    public class LoginResponse
    {
        public string? AccessToken { get; set; }
        
        public string? RefreshToken { get; set; }
        
        public int? Id { get; set; }
        
        public string? FirstName { get; set; }
        
        public string? LastName { get; set; }
        
        public string? Email { get; set; }
        
        public string? UserName { get; set; }
        
        public string? Gender { get; set; }
        
        public string? ImageUrl { get; set; }
    }
}