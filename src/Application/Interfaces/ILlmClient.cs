using CodeCrafters.ClaudeCode.Domain.Tools;

namespace CodeCrafters.ClaudeCode.Application.Interfaces;

public record ToolCallRequest(string FunctionName, Dictionary<string, string> Arguments);

public record LlmResponse(string? Text, ToolCallRequest? ToolCall);

public interface ILlmClient
{
	Task<LlmResponse> CompleteChatAsync(IEnumerable<string> messages, IEnumerable<IAgentTool> tools);
}

