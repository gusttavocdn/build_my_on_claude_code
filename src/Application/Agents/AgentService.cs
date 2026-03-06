using CodeCrafters.ClaudeCode.Application.Interfaces;
using CodeCrafters.ClaudeCode.Application.Tools;

namespace CodeCrafters.ClaudeCode.Application.Agents;

public class AgentService(ILlmClient llmClient, ToolRegistry toolRegistry) : IAgentService
{
	public async Task<int> RunAsync(string prompt)
	{
		var response = await llmClient.CompleteChatAsync([prompt], toolRegistry.GetAll());

		if (response.ToolCall is not null)
		{
			var tool = toolRegistry.Resolve(response.ToolCall.FunctionName);

			if (tool is null)
			{
				Console.Error.WriteLine($"Unknown tool: {response.ToolCall.FunctionName}");
				return 1;
			}

			var result = await tool.ExecuteAsync(response.ToolCall.Arguments);
			Console.WriteLine(result);
			return 0;
		}

		Console.Error.WriteLine("Logs from your program will appear here!");
		Console.Write(response.Text);
		return 0;
	}
}
