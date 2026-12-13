using API_BDD_Acceptance_Test.Models.Auth;
using API_BDD_Acceptance_Test.Models.Carts;
using API_BDD_Acceptance_Test.Models.Products;
using API_BDD_Acceptance_Test.Models.Users;

namespace API_BDD_Acceptance_Test.Core.Context
{
    public class ScenarioData
    {
        public string? AccessToken { get; set; }
        
        public HttpResponseMessage? Response { get; set; }
        
        public string? ResponseContent { get; set; }
        
        public LoginResponse? LoginResponse { get; set; }
        
        public GetCurrentUserResponse? GetCurrentUserResponse { get; set; }
        
        public GetUsersResponse? GetUsersResponse { get; set; }
        
        public AddNewUserResponse? AddNewUserResponse { get; set; }
        
        public UpdateProductResponse? UpdateProductResponse { get; set; }
        
        public SearchProductResponse? SearchProductResponse { get; set; }
        
        public CartResponse? CartResponse { get; set; }
    }
}