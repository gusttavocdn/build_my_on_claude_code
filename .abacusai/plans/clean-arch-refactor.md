# Clean Architecture Refactor Plan

## Context

- Single project: `CodeCrafters.ClaudeCode.csproj` (net9.0)
- All logic lives in `src/Program.cs` (94 lines, top-level statements)
- Uses `OpenAI` SDK v2.2.0 via OpenRouter
- Currently has one tool: `Read` (reads a file by name, searches project root)
- Scope: structural refactor only — no new behavior, no new tools
- DI: `Microsoft.Extensions.DependencyInjection`
- Layout: single project, organised by folders

---

## Target Folder Structure

```
src/
├── Program.cs                              ← composition root only
│
├── Domain/
│   └── Tools/
│       └── IAgentTool.cs                   ← tool contract
│
├── Application/
│   ├── Agents/
│   │   ├── IAgentService.cs
│   │   └── AgentService.cs                 ← orchestrates chat + tool dispatch
│   ├── Tools/
│   │   └── ToolRegistry.cs                 ← resolves IAgentTool by name
│   └── Interfaces/
│       └── ILlmClient.cs                   ← abstraction over the LLM provider
│
├── Infrastructure/
│   ├── AI/
│   │   └── OpenRouterClient.cs             ← wraps OpenAI ChatClient, implements ILlmClient
│   ├── Tools/
│   │   └── ReadFileTool.cs                 ← implements IAgentTool
│   └── Configuration/
│       └── AppSettings.cs                  ← reads + validates env vars
```

---

## Dependency Rule

```
Domain  ←  Application  ←  Infrastructure  ←  Program.cs (composition root)
```

No inner layer references an outer one. All cross-boundary communication goes through interfaces.

---

## Step-by-Step Implementation

### Step 1 — Add NuGet package
Add `Microsoft.Extensions.DependencyInjection` to the `.csproj`.

### Step 2 — Domain layer: `IAgentTool`
**File:** `src/Domain/Tools/IAgentTool.cs`

```
interface IAgentTool
{
    string Name { get; }
    string Description { get; }
    object Parameters { get; }        // JSON schema object for the LLM
    Task<string> ExecuteAsync(Dictionary<string, string> arguments);
}
```

### Step 3 — Application layer: `ILlmClient`
**File:** `src/Application/Interfaces/ILlmClient.cs`

```
interface ILlmClient
{
    Task<LlmResponse> CompleteChatAsync(
        IEnumerable<ChatMessage> messages,
        IEnumerable<IAgentTool> tools);
}

record LlmResponse(string? Text, ToolCallRequest? ToolCall);
record ToolCallRequest(string FunctionName, Dictionary<string, string> Arguments);
```
These records live in the Application layer (they are simple DTOs carrying data across the boundary).

### Step 4 — Application layer: `ToolRegistry`
**File:** `src/Application/Tools/ToolRegistry.cs`

Holds a dictionary of `IAgentTool` instances keyed by `Name`. Resolves a tool by name. Exposes the full list so `ILlmClient` can build `ChatCompletionOptions`.

### Step 5 — Application layer: `IAgentService` + `AgentService`
**Files:** `src/Application/Agents/IAgentService.cs`, `src/Application/Agents/AgentService.cs`

`AgentService` takes `ILlmClient` and `ToolRegistry` via constructor injection. Its `RunAsync(string prompt)` method:
1. Sends the prompt to `ILlmClient`
2. If the response has a `ToolCall`, resolves it via `ToolRegistry` and executes it
3. Writes tool result or final text to the appropriate output (stdout / stderr as today)

### Step 6 — Infrastructure layer: `AppSettings`
**File:** `src/Infrastructure/Configuration/AppSettings.cs`

Reads `OPENROUTER_API_KEY` and `OPENROUTER_BASE_URL`, throws with a clear message if the key is missing. Returns a typed settings object.

### Step 7 — Infrastructure layer: `OpenRouterClient`
**File:** `src/Infrastructure/AI/OpenRouterClient.cs`

Implements `ILlmClient`. Owns the `ChatClient` instance. Converts `IAgentTool` list into `ChatTool` objects and builds `ChatCompletionOptions`. Maps the SDK response into `LlmResponse`.

### Step 8 — Infrastructure layer: `ReadFileTool`
**File:** `src/Infrastructure/Tools/ReadFileTool.cs`

Implements `IAgentTool`. Moves the file-reading logic out of `Program.cs`. Receives `projectRoot` as a constructor parameter.

### Step 9 — Slim down `Program.cs`
**File:** `src/Program.cs`

Keep only:
- Arg validation
- `projectRoot` resolution
- `AppSettings` instantiation
- `IServiceCollection` setup (register `OpenRouterClient`, `ReadFileTool`, `ToolRegistry`, `AgentService`)
- `AgentService.RunAsync(prompt)` call

---

## Files to Create

| File | Action |
|---|---|
| `src/Domain/Tools/IAgentTool.cs` | Create |
| `src/Application/Interfaces/ILlmClient.cs` | Create |
| `src/Application/Tools/ToolRegistry.cs` | Create |
| `src/Application/Agents/IAgentService.cs` | Create |
| `src/Application/Agents/AgentService.cs` | Create |
| `src/Infrastructure/Configuration/AppSettings.cs` | Create |
| `src/Infrastructure/AI/OpenRouterClient.cs` | Create |
| `src/Infrastructure/Tools/ReadFileTool.cs` | Create |
| `src/Program.cs` | Rewrite (composition root only) |
| `CodeCrafters.ClaudeCode.csproj` | Add DI package reference |
