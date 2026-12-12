using Reqnroll;

namespace DefaultNamespace;

public class GetCurrentUserStep
{
    private readonly ScenarioData _scenarioData;
    private readonly AuthService _authService;

    public GetCurrentUserStep(ScenarioData scenarioData, AuthService authService)
    {
        _scenarioData = scenarioData;
        _authService = new AuthService();
    }
    
    [Given(@"the get current user request set with valid auth token")]
    public void GivenTheGetCurrentUserRequestSetWithValidAuthToken()
    {
        var authToken = _scenarioData.AccessToken;
    }

    [Given(@"the get current user request set with invalid (.*)")]
    public void GivenTheGetCurrentUserRequestSetWithInvalidAuthToken()
    {
        
    }

    [When(@"the get current user request is called")]
    public void WhenTheGetCurrentUserRequestIsCalled()
    {
        
    }

    [Then(@"the response status code should be (.*)")]
    public void ThenTheResponseStatusCodeShouldBe()
    {
        
    }
}