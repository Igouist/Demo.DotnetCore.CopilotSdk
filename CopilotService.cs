using GitHub.Copilot.SDK;

namespace Demo.DotnetCore.CopilotSdk;

public class CopilotService
{
    private const string Prompt = "請用繁體中文隨機講一則跟軟體工程師有關的笑話";
    
    // see: https://docs.github.com/en/enterprise-cloud@latest/copilot/how-tos/copilot-sdk/auth/authenticate
    private static CopilotClient CreateClient()
    {
        var token = Environment.GetEnvironmentVariable("COPILOT_GITHUB_TOKEN");
        var options = string.IsNullOrEmpty(token)
            ? null
            : new CopilotClientOptions { GitHubToken = token };
        return new CopilotClient(options);
    }

    public virtual async Task<IList<ModelInfo>> ListModelsAsync()
    {
        await using var client = CreateClient();

        return await client.ListModelsAsync();
    }

    public virtual async Task<string> AskAsync()
    {
        await using var client = CreateClient();

        await using var session = await client.CreateSessionAsync(new SessionConfig
        {
            Model = "auto",
            OnPermissionRequest = PermissionHandler.ApproveAll
        });

        var response = await session.SendAndWaitAsync(new MessageOptions
        {
            Prompt = Prompt
        });

        return response?.Data?.Content ?? string.Empty;
    }
}
