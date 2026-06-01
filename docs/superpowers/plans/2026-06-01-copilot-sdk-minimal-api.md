# Copilot SDK Minimal API Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a .NET 8 Minimal API with a single `GET /copilot/ping` endpoint that sends a fixed prompt to GPT-5 via the GitHub Copilot SDK and returns the response as JSON.

**Architecture:** Two-file Minimal API — `CopilotService.cs` wraps the SDK call, `Program.cs` registers DI and maps the route. The service creates a short-lived `CopilotClient` per request (suitable for demo use). A test project covers the endpoint using a fake subclass to avoid calling the real SDK.

**Tech Stack:** .NET 8, `GitHub.Copilot.SDK` (v0.1.25+), xUnit, `Microsoft.AspNetCore.Mvc.Testing`

---

## File Map

| Action | Path | Responsibility |
|--------|------|----------------|
| Create | `Demo.DotnetCore.CopilotSdk.csproj` | Project definition, SDK reference |
| Create | `Program.cs` | WebApp setup, DI registration, route mapping |
| Create | `CopilotService.cs` | Copilot SDK invocation, prompt, model config |
| Create | `Demo.DotnetCore.CopilotSdk.Tests/Demo.DotnetCore.CopilotSdk.Tests.csproj` | Test project definition |
| Create | `Demo.DotnetCore.CopilotSdk.Tests/CopilotPingEndpointTests.cs` | Integration test for GET /copilot/ping |

---

## Task 1: Scaffold the API project

**Files:**
- Create: `Demo.DotnetCore.CopilotSdk.csproj`
- Create: `Program.cs` (template boilerplate, will be replaced)

- [ ] **Step 1: Scaffold minimal web project in the working directory**

Run in `c:\Repos\Demo.DotnetCore.CopilotSdk`:
```powershell
dotnet new web -f net8.0 --force
```
Expected output: `The template "ASP.NET Core Empty" was created successfully.`

- [ ] **Step 2: Add the GitHub Copilot SDK package**

```powershell
dotnet add package GitHub.Copilot.SDK
```
Expected output: Package added, version `0.1.x` resolved.

- [ ] **Step 3: Verify project builds with template**

```powershell
dotnet build
```
Expected output: `Build succeeded.`

---

## Task 2: Create the test project

**Files:**
- Create: `Demo.DotnetCore.CopilotSdk.Tests/Demo.DotnetCore.CopilotSdk.Tests.csproj`

- [ ] **Step 1: Scaffold the xUnit test project**

```powershell
dotnet new xunit -o Demo.DotnetCore.CopilotSdk.Tests -f net8.0
```

- [ ] **Step 2: Add required test packages**

```powershell
dotnet add Demo.DotnetCore.CopilotSdk.Tests package Microsoft.AspNetCore.Mvc.Testing
```

- [ ] **Step 3: Add project reference from test to API**

```powershell
dotnet add Demo.DotnetCore.CopilotSdk.Tests reference Demo.DotnetCore.CopilotSdk.csproj
```

- [ ] **Step 4: Create a solution and add both projects**

```powershell
dotnet new sln -n Demo.DotnetCore.CopilotSdk
dotnet sln add Demo.DotnetCore.CopilotSdk.csproj
dotnet sln add Demo.DotnetCore.CopilotSdk.Tests/Demo.DotnetCore.CopilotSdk.Tests.csproj
```

- [ ] **Step 5: Verify test project builds**

```powershell
dotnet build Demo.DotnetCore.CopilotSdk.Tests
```
Expected output: `Build succeeded.`

---

## Task 3: Write the failing integration test

**Files:**
- Create: `Demo.DotnetCore.CopilotSdk.Tests/CopilotPingEndpointTests.cs`

- [ ] **Step 1: Write the test**

Create `Demo.DotnetCore.CopilotSdk.Tests/CopilotPingEndpointTests.cs`:

```csharp
using System.Net;
using System.Text.Json;
using Demo.DotnetCore.CopilotSdk;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.DotnetCore.CopilotSdk.Tests;

public class CopilotPingEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CopilotPingEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace CopilotService singleton with a fake that never calls the real SDK
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(CopilotService));
                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddSingleton<CopilotService, FakeCopilotService>();
            });
        });
    }

    [Fact]
    public async Task Get_CopilotPing_Returns200WithResponseKey()
    {
        var client = _factory.CreateClient();

        var httpResponse = await client.GetAsync("/copilot/ping");

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);

        var body = await httpResponse.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(body);
        Assert.True(json.RootElement.TryGetProperty("response", out var prop));
        Assert.Equal("OK", prop.GetString());
    }
}

// Fake subclass — returns a canned reply without touching the SDK
internal class FakeCopilotService : CopilotService
{
    public override Task<string> AskAsync() => Task.FromResult("OK");
}
```

- [ ] **Step 2: Run test to confirm it fails (Program/CopilotService don't exist yet)**

```powershell
dotnet test Demo.DotnetCore.CopilotSdk.Tests --no-build 2>&1 | Select-Object -First 20
```
Expected: Build error — `CopilotService` and `Program` not defined yet.

---

## Task 4: Implement CopilotService

**Files:**
- Create: `CopilotService.cs`

- [ ] **Step 1: Write CopilotService**

Create `CopilotService.cs`:

```csharp
using GitHub.Copilot;

namespace Demo.DotnetCore.CopilotSdk;

public class CopilotService
{
    private const string Prompt = "如果你接收到這則訊息，回覆我 OK";

    public virtual async Task<string> AskAsync()
    {
        // TODO: set the COPILOT_GITHUB_TOKEN environment variable before running
        var token = Environment.GetEnvironmentVariable("COPILOT_GITHUB_TOKEN");

        await using var client = new CopilotClient(new CopilotClientOptions
        {
            GitHubToken = token
        });

        await using var session = await client.CreateSessionAsync(new SessionConfig
        {
            Model = "gpt-5",
            OnPermissionRequest = PermissionHandler.ApproveAll
        });

        var response = await session.SendAndWaitAsync(new MessageOptions
        {
            Prompt = Prompt
        });

        return response?.Data.Content ?? string.Empty;
    }
}
```

---

## Task 5: Wire up Program.cs

**Files:**
- Modify: `Program.cs`

- [ ] **Step 1: Replace Program.cs with minimal API setup**

Overwrite `Program.cs` with:

```csharp
using Demo.DotnetCore.CopilotSdk;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CopilotService>();

var app = builder.Build();

app.MapGet("/copilot/ping", async (CopilotService copilot) =>
{
    var reply = await copilot.AskAsync();
    return Results.Ok(new { response = reply });
});

app.Run();

// Required for WebApplicationFactory in tests
public partial class Program { }
```

---

## Task 6: Run tests and verify

- [ ] **Step 1: Build everything**

```powershell
dotnet build
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 2: Run all tests**

```powershell
dotnet test
```
Expected:
```
Test summary: total: 1, failed: 0, succeeded: 1, skipped: 0
```

- [ ] **Step 3: Commit**

```powershell
git init
git add Demo.DotnetCore.CopilotSdk.csproj Program.cs CopilotService.cs Demo.DotnetCore.CopilotSdk.Tests/ Demo.DotnetCore.CopilotSdk.sln docs/
git commit -m "feat: add GET /copilot/ping endpoint using GitHub Copilot SDK"
```
