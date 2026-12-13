using System.Net;
using FluentAssertions;

namespace API_BDD_Acceptance_Test.Utils;

public static class AssertionHelper
{
    public static void VerifyStatusCode(
        HttpResponseMessage response,
        HttpStatusCode expectedStatusCode)
    {
        response.StatusCode.Should().Be(expectedStatusCode);
    }
}