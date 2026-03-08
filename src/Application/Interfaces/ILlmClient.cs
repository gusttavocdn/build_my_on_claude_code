using CodeCrafters.ClaudeCode.Domain.Tools;
using OpenAI.Chat;

namespace CodeCrafters.ClaudeCode.Application.Interfaces;

public record ToolCallRequest(string FunctionName, Dictionary<string, string> Arguments, string ToolId);

public record LlmResponse(string? Text, ToolCallRequest? ToolCall);

public interface ILlmClient
{
	Task<LlmResponse> CompleteChatAsync(List<ChatMessage> messages, IEnumerable<IAgentTool> tools);
}

