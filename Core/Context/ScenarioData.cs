namespace DefaultNamespace
{
    public class ScenarioData
    {
        public string? AccessToken { get; set; }
        
        public HttpResponseMessage? Response { get; set; }
        
        public string? ResponseContent { get; set; }
        
        public LoginResponse? LoginResponse { get; set; }
    }
}