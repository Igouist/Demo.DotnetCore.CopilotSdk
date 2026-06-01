# Design Spec: .NET 8 Minimal API with GitHub Copilot SDK

**Date:** 2026-06-01  
**Status:** Approved

---

## Overview

A .NET 8 Minimal API project that demonstrates how to integrate the GitHub Copilot SDK (`GitHub.Copilot.SDK`) into a web application. The project exposes a single GET endpoint that sends a fixed prompt to GPT-5 via the Copilot SDK and returns the model's response as JSON.

This project is intended purely as a demonstration of the SDK integration pattern and is not production-ready.

---

## Endpoint

| Method | Path | Description |
|--------|------|-------------|
| GET | `/copilot/ping` | Sends fixed prompt to GPT-5 via Copilot SDK, returns response as JSON |

**Response format:**
```json
{
  "response": "<GPT-5 reply text>"
}
```

**Fixed prompt (hardcoded):**
```
如果你接收到這則訊息，回覆我 OK
```

---

## Project Structure

```
Demo.DotnetCore.CopilotSdk/
├── Program.cs           ← WebApplication setup, DI registration, route definition
├── CopilotService.cs    ← GitHub Copilot SDK interaction logic
└── Demo.DotnetCore.CopilotSdk.csproj
```

---

## Architecture

### Program.cs

- Creates a `WebApplication` using Minimal API pattern
- Registers `CopilotService` with the DI container as **singleton**
- Maps `GET /copilot/ping` to a handler that calls `CopilotService.AskAsync()`
- Serializes the result to `{ "response": "..." }` and returns it

### CopilotService.cs

- Reads GitHub Token from environment variable `COPILOT_GITHUB_TOKEN` (marked as TODO)
- Instantiates `CopilotClient` with the token
- Calls `CreateSessionAsync(model: "gpt-5")` to start a conversation session
- Calls `SendAndWaitAsync(prompt)` with the fixed prompt
- Returns the full response text as a string

---

## Data Flow

```
Client
  │
  └─ GET /copilot/ping
        │
        ▼
  Program.cs (route handler)
        │
        └─ CopilotService.AskAsync()
              │
              ├─ Read COPILOT_GITHUB_TOKEN (TODO)
              ├─ new CopilotClient(token)
              ├─ CreateSessionAsync(model: "gpt-5")
              ├─ SendAndWaitAsync("如果你接收到這則訊息，回覆我 OK")
              └─ return response text
        │
        ▼
  HTTP 200: { "response": "OK" }
```

---

## Authentication

The SDK requires a GitHub Token with Copilot access. This token is read from the environment variable `COPILOT_GITHUB_TOKEN`. In the codebase, the token retrieval line is marked with a `// TODO` comment and left empty to avoid storing credentials in source control.

---

## Dependencies

| Package | Purpose |
|---------|---------|
| `GitHub.Copilot.SDK` | GitHub Copilot agent runtime SDK |

Target framework: `.NET 8`

---

## Error Handling

No explicit error handling. For demo purposes, exceptions propagate naturally. ASP.NET Core's default middleware returns HTTP 500 on unhandled exceptions.

---

## Out of Scope

- Streaming responses
- Multiple endpoints
- Request parameters or dynamic prompts
- Authentication/authorization on the API itself
- Logging or telemetry
- Unit tests
