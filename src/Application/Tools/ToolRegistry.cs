using CodeCrafters.ClaudeCode.Domain.Tools;

namespace CodeCrafters.ClaudeCode.Application.Tools;

public class ToolRegistry
{
	private readonly Dictionary<string, IAgentTool> _tools = new();

	public void Register(IAgentTool tool) => _tools[tool.Name] = tool;

	public IAgentTool? Resolve(string name) => _tools.TryGetValue(name, out var tool) ? tool : null;

	public IEnumerable<IAgentTool> GetAll() => _tools.Values;
}
