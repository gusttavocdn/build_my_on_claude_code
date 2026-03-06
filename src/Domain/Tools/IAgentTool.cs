namespace CodeCrafters.ClaudeCode.Domain.Tools;

public interface IAgentTool
{
	string Name { get; }
	string Description { get; }
	object Parameters { get; }
	Task<string> ExecuteAsync(Dictionary<string, string> arguments);
}
