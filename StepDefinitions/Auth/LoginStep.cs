using System.Net;
using FluentAssertions;
using Reqnroll;

namespace DefaultNamespace
{
    [Binding]
    public class LoginStep
    {
        private readonly ScenarioData? _scenarioData;
        
        private readonly AuthService? _authService;
        
        private LoginRequest? _loginRequest;

        public LoginStep(ScenarioData scenarioData, AuthService authService)
        {
            _scenarioData = scenarioData;
            _authService = new AuthService();
        }

        [Given(@"User set with valid credentials")]
        public void GivenIHaveALoginRequest()
        {
            _loginRequest = new LoginRequest
            {
                Username = "emilys",
                Password = "emilyspass",
            };
        }

        [When(@"the login POST request is called")]
        public async Task WhenILogin()
        {
            _scenarioData?.Response = await _authService?.Login(_loginRequest);
        }

        [Then(@"the user logged in successfully")]
        public void ThenTheLoginRequestIsValid()
        {
            _scenarioData?.Response!.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}