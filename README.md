# Demo.DotnetCore.CopilotSdk

示範如何在 .NET 8 Minimal API 中串接 [GitHub Copilot SDK](https://github.com/github/copilot-sdk)，透過 API 呼叫 AI 模型並取得回應。

## 需求

- .NET 8 SDK

## 執行

```bash
dotnet run
```

預設會在 `http://localhost:5000` 啟動。

## 端點

| 方法 | 路徑 | 說明 |
|------|------|------|
| GET | `/copilot/models` | 列出目前帳號可用的模型 |
| GET | `/copilot/ping` | 送出固定 prompt，回傳 AI 回應 |

### 範例回應

**GET /copilot/ping**
```json
{
  "response": "為什麼工程師不喜歡大自然？因為裡面有太多 bug。"
}
```

## 認證

SDK 會依以下優先順序自動選擇認證來源（由高到低）：

| 優先順序 | 來源 |
|---------|------|
| 1 | 程式碼中明確傳入的 `GitHubToken` |
| 2 | HMAC Key 環境變數 |
| 3 | 直接 API Token 環境變數 |
| 4 | 標準 Token 環境變數（`COPILOT_GITHUB_TOKEN`、`GH_TOKEN`、`GITHUB_TOKEN`） |
| 5 | Copilot CLI login 儲存的 OAuth 憑證 |
| 6 | `gh auth login` 儲存的憑證 |

本機開發只需執行過 `gh auth login` 或 Copilot CLI 登入，即可直接啟動，無需額外設定。

在 CI/CD 或無互動式登入的環境中，請設定環境變數：

```bash
# Windows
set COPILOT_GITHUB_TOKEN=your_token_here

# Linux / macOS
export COPILOT_GITHUB_TOKEN=your_token_here
```

詳見 [官方認證文件](https://docs.github.com/en/enterprise-cloud@latest/copilot/how-tos/copilot-sdk/auth/authenticate)。
