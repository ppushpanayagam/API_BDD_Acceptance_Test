# API BDD Acceptance Test Framework

An API acceptance-testing project built with C#, .NET 11, Reqnroll, and NUnit. Scenarios are written in Gherkin and exercise the DummyJSON API through a small HTTP-client and service layer. NUnit runs the generated tests, FluentAssertions verifies behavior, Bogus creates user test data, and Allure produces the test report.

## What is covered

The feature files cover the challenge exercises and related negative cases:

| Area | Coverage |
|---|---|
| Auth | Successful login; invalid username, invalid password, and empty-password login; authenticated current-user lookup; invalid and expired token examples |
| Users | Count users with red hair; submit a generated new-user request; invalid endpoint cases |
| Products | Search for iPhone 13 Pro and check its price; retrieve the 15th product with pagination; update product 121; invalid endpoint/product ID cases |
| Cart | Add five products and calculate the discounted percentage from the response; delete a cart; invalid cart ID case |

The test run currently discovers 18 NUnit test cases, including the examples in scenario outlines and additional negative scenarios. The feature files, rather than this count, are the source of truth for the active coverage.

## Framework architecture

Each Gherkin scenario is connected to its implementation through Reqnroll step bindings:

1. **Features** (`Features/**/*.feature`) describe API behavior in Gherkin.
2. **Step definitions** (`StepDefinitions/`) prepare requests, call services, and verify responses.
3. **Scenario state** (`Core/Context/ScenarioData.cs`) carries responses, deserialized models, and authentication data within a scenario.
4. **Services** (`Services/`) map operations to endpoint constants and delegate HTTP calls.
5. **HTTP client** (`Core/ApiClient/`) provides `IApiClient` and `HttpApiClient`. Requests use per-request `HttpRequestMessage` objects; bearer authorization is set on that request rather than shared default headers.
6. **Models and utilities** (`Models/`, `Utils/`) represent payloads/responses, deserialize JSON, and provide shared assertions or test data.
7. **Hooks** (`Hooks/Hooks.cs`) clean Allure results before a test run and generate the HTML report after the run.

Endpoint paths are centralized in `Core/Constants/Endpoints.cs`. This keeps service methods separate from scenario wording and HTTP transport.

## Project layout

```text
Config/             API base URL and timeout settings
Core/
  ApiClient/        HTTP client abstraction, implementation, and factory
  Configuration/   Settings model and configuration loader
  Constants/        API endpoint paths
  Context/          Reqnroll scenario state
Features/           Gherkin feature files organized by resource
Fixtures/           Authentication token test data
Hooks/              Test-run setup and teardown
Models/              Request and response types
Services/            Auth, user, product, and cart API operations
StepDefinitions/     Gherkin bindings and assertions
Utils/               Response, assertion, auth, and user helpers
Reports/              Allure results and generated HTML report
```

Reqnroll generates the `*.feature.cs` test code from the `.feature` files. Update the Gherkin files, not their generated code-behind files.

## Requirements

- .NET SDK 11 (the project targets `net11.0`)
- Allure command-line tool available as `allure` on `PATH` when using the automatic report hook
- Network access to the configured API endpoint

## Configuration

The default settings are in `Config/appSettings.json`:

```json
{
  "AppSettings": {
    "BaseUrl": "https://dummyjson.com",
    "Timeout": 30
  }
}
```

`Core/Configuration/ConfigurationManager.cs` binds the `AppSettings` section to `AppSettings`. `ApiClientFactory` uses `BaseUrl` as the `HttpClient` base address and applies `Timeout` in seconds. The project copies the settings file to the build output. Run commands from the project root because the configuration loader resolves the file relative to the current working directory.

Authentication test tokens are stored in `Fixtures/AuthTokens.json` and copied to the build output. Keep real credentials and sensitive tokens out of committed test fixtures; use non-production test values.

## Run the tests

From the repository root:

```bash
dotnet restore
dotnet test
```

The tests call the live configured API; they are not isolated unit tests. A network outage, API throttling, or changes to public sample data can affect results.

## Allure reports

The `[AfterTestRun]` hook runs the Allure CLI to generate the report after tests finish. The expected output is:

- Raw results: `Reports/allure-results`
- HTML report: `Reports/allure-report`

Open `Reports/allure-report/index.html` after a successful run. To generate the report manually:

```bash
allure generate Reports/allure-results --clean -o Reports/allure-report
```

If report generation fails, confirm that the Allure CLI is installed and available on `PATH`. The hook checks the CLI exit code and raises an error when report generation fails.

## Known Limitation

- **Empty auth token:** The mock API currently responds with `200` when the current-user endpoint is called without an auth token. The expected unauthorized behavior cannot be asserted against this mock response, so the empty-token example remains commented out.
- **GET after create/update:** The mock API simulates create and update operations but does not reliably persist the changes. Therefore, a follow-up GET to verify that a created user or updated user/product is available is not possible as a meaningful persistence check; validate the returned create/update response instead.

## Note on AI usage

AI was used only to review the framework and prepare the content in this README. AI was not used to generate the application or test code.
