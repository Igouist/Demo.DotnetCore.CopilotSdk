using Demo.DotnetCore.CopilotSdk;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CopilotService>();

var app = builder.Build();

app.MapGet("/copilot/models", async (CopilotService copilot) =>
{
    var models = await copilot.ListModelsAsync();
    return Results.Ok(models);
});

app.MapGet("/copilot/ping", async (CopilotService copilot) =>
{
    var reply = await copilot.AskAsync();
    return Results.Ok(new { response = reply });
});

app.Run();

// Required for WebApplicationFactory in tests
public partial class Program { }
