# RestSharp Reqnroll API Integration Tests

API integration test framework built with .NET 9, RestSharp, Reqnroll (BDD), and MSTest.

## Tech Stack

- **.NET 9** - Runtime
- **MSTest** - Test runner
- **Reqnroll** - BDD framework (Gherkin feature files + step definitions)
- **RestSharp** - HTTP client for API calls
- **Shouldly** - Assertion library
- **NLog** - Logging (console + file)

## Project Structure

```
RestSharpReqnrollApi.IntegrationTests/
├── Features/                     # Gherkin feature files
│   ├── Users.feature             # User API scenarios (GET single/list, 404)
│   └── Posts.feature             # Post API scenarios (CRUD, filter, comments)
├── StepDefinitions/              # Step definition bindings
│   ├── UsersStepDefinitions.cs   # Shared steps (GET, DELETE, status code) + user steps
│   └── PostsStepDefinitions.cs   # Post-specific steps (create, update, filter)
├── Hooks/                        # Reqnroll lifecycle hooks
│   └── TestHooks.cs              # Before/After hooks for test run, feature, scenario, step
├── Models/                       # Response/request DTOs
│   └── UserResponse.cs           # User, Post, Comment, CreatePostRequest
├── Support/                      # Test infrastructure
│   ├── ApiClient.cs              # RestSharp client wrapper (injected via Reqnroll DI)
│   └── EnvironmentConfig.cs      # Static config holder (BaseUrl, Environment)
├── Environments/                 # Runsettings per environment
│   ├── dev.runsettings
│   └── prod.runsettings
├── nlog.config                   # NLog configuration (console + file targets)
└── RestSharpReqnrollApi.IntegrationTests.csproj
```

## How It Works

### BDD with Reqnroll

Tests are written in **Gherkin** (`.feature` files) and mapped to C# step definitions via Reqnroll bindings:

```gherkin
Scenario: Get a single user
    Given the API is available
    When I send a GET request to "/users/1"
    Then the response status code should be 200
    And the response should contain user with name "Leanne Graham"
```

### Dependency Injection

`ApiClient` is automatically injected into step definitions by Reqnroll's built-in DI container. This shares the RestSharp client and last response across steps within a scenario.

### Environment Configuration

Runsettings files in `Environments/` define `BaseUrl` and `Environment` per target:

```xml
<TestRunParameters>
    <Parameter name="BaseUrl" value="https://jsonplaceholder.typicode.com" />
    <Parameter name="Environment" value="Dev" />
</TestRunParameters>
```

The `BeforeTestRun` hook reads these via MSTest's `TestContext.Properties` and populates `EnvironmentConfig`. If no runsettings file is provided, defaults to Dev.

### Hooks

`TestHooks.cs` provides lifecycle logging at every level:

| Hook | Logs |
|---|---|
| `BeforeTestRun` / `AfterTestRun` | Environment, base URL, test run start/finish |
| `BeforeFeature` / `AfterFeature` | Feature name |
| `BeforeScenario` / `AfterScenario` | Scenario name, PASSED/FAILED status, error on failure |
| `BeforeStep` / `AfterStep` | Step type (Given/When/Then) and text, failure details |

### Logging

NLog writes to both **console** and **file**:
- Console: colored output during test execution
- File: daily rolling log at `bin/Debug/net9.0/logs/test-{date}.log`

Sample log output:
```
2026-03-28 18:52:23 | INFO  | ==================== Test Run Started ====================
2026-03-28 18:52:23 | INFO  |   Environment: Dev
2026-03-28 18:52:23 | INFO  |   Base URL:    https://jsonplaceholder.typicode.com
2026-03-28 18:52:23 | INFO  | ---------- Feature Started: Users API ----------
2026-03-28 18:52:23 | INFO  |   Scenario Started: Get a single user
2026-03-28 18:52:23 | INFO  |     Step: Given the API is available
2026-03-28 18:52:23 | INFO  |   Scenario Finished: Get a single user [PASSED]
```

### API Under Test

Tests run against [JSONPlaceholder](https://jsonplaceholder.typicode.com), a free REST API for testing.

### Test Scenarios (10 total)

**Users** (3 scenarios):
- Get a single user by ID
- Get list of all users
- Get a non-existent user (404)

**Posts** (7 scenarios):
- Get all posts
- Get a single post by ID
- Get comments for a post (nested resource)
- Create a new post (POST)
- Update a post (PUT)
- Delete a post (DELETE)
- Filter posts by userId (query parameter)

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## Running Tests

### Default (Dev)

```bash
dotnet test
```

### With Environment

```bash
dotnet test --settings Environments/dev.runsettings
dotnet test --settings Environments/prod.runsettings
```

### With Detailed Output

```bash
dotnet test --settings Environments/dev.runsettings --verbosity normal
```

### Run a Specific Feature

```bash
dotnet test --filter "DisplayName~Users"
dotnet test --filter "DisplayName~Posts"
```

### Run a Specific Scenario

```bash
dotnet test --filter "DisplayName~Create a new post"
```

## Adding New Tests

1. Create a `.feature` file in `Features/` with Gherkin scenarios
2. Add step definitions in `StepDefinitions/` with `[Binding]` attribute
3. Add request/response models in `Models/` if needed
4. Run `dotnet test` to verify

## Adding a New Environment

1. Create a new `.runsettings` file in `Environments/`
2. Set `BaseUrl` and `Environment` in `<TestRunParameters>`
3. Run with `dotnet test --settings Environments/{name}.runsettings`
