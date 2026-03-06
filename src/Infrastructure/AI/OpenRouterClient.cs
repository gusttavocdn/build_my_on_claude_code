using System.ClientModel;
using System.Text.Json;
using CodeCrafters.ClaudeCode.Application.Interfaces;
using CodeCrafters.ClaudeCode.Domain.Tools;
using CodeCrafters.ClaudeCode.Infrastructure.Configuration;
using OpenAI;
using OpenAI.Chat;

namespace CodeCrafters.ClaudeCode.Infrastructure.AI;

public class OpenRouterClient : ILlmClient
{
	private readonly ChatClient _chatClient;

	public OpenRouterClient(AppSettings settings)
	{
		_chatClient = new ChatClient(
			model: "anthropic/claude-haiku-4.5",
			credential: new ApiKeyCredential(settings.ApiKey),
			options: new OpenAIClientOptions { Endpoint = new Uri(settings.BaseUrl) });
	}

	public async Task<LlmResponse> CompleteChatAsync(IEnumerable<string> messages, IEnumerable<IAgentTool> tools)
	{
		var options = new ChatCompletionOptions();

		foreach (var tool in tools)
		{
			options.Tools.Add(ChatTool.CreateFunctionTool(
				functionName: tool.Name,
				functionDescription: tool.Description,
				functionParameters: BinaryData.FromObjectAsJson(tool.Parameters)));
		}

		var chatMessages = messages.Select(m => new UserChatMessage(m)).Cast<ChatMessage>().ToList();
		ChatCompletion response = await _chatClient.CompleteChatAsync(chatMessages, options);

		if (response.ToolCalls.Count > 0)
		{
			var toolCall = response.ToolCalls[0];
			var arguments = toolCall.FunctionArguments.ToObjectFromJson<Dictionary<string, string>>()
				?? new Dictionary<string, string>();

			return new LlmResponse(null, new ToolCallRequest(toolCall.FunctionName, arguments));
		}

		return new LlmResponse(response.Content[0].Text, null);
	}
}
