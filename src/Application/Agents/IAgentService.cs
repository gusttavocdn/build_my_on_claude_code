namespace CodeCrafters.ClaudeCode.Application.Agents;

public interface IAgentService
{
	Task<int> RunAsync(string prompt);
}
