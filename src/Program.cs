using CodeCrafters.ClaudeCode.Application.Agents;
using CodeCrafters.ClaudeCode.Application.Interfaces;
using CodeCrafters.ClaudeCode.Application.Tools;
using CodeCrafters.ClaudeCode.Infrastructure.AI;
using CodeCrafters.ClaudeCode.Infrastructure.Configuration;
using CodeCrafters.ClaudeCode.Infrastructure.Tools;
using Microsoft.Extensions.DependencyInjection;

// var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
// Directory.SetCurrentDirectory(projectRoot);
var projectRoot = Directory.GetCurrentDirectory();

if (args.Length < 2 || args[0] != "-p")
	throw new Exception("Usage: program -p <prompt>");

var prompt = args[1];

if (string.IsNullOrEmpty(prompt))
	throw new Exception("Prompt must not be empty");

var services = new ServiceCollection();

var settings = new AppSettings();
services.AddSingleton(settings);
services.AddSingleton(new ReadTool(projectRoot));
services.AddSingleton(new WriteTool(projectRoot));
services.AddSingleton<BashTool>();
services.AddSingleton<ILlmClient, OpenRouterClient>();
services.AddSingleton<ToolRegistry>(sp =>
{
	var registry = new ToolRegistry();
	registry.Register(sp.GetRequiredService<ReadTool>());
	registry.Register(sp.GetRequiredService<WriteTool>());
	registry.Register(sp.GetRequiredService<BashTool>());
	return registry;
});
services.AddSingleton<IAgentService, AgentService>();

var provider = services.BuildServiceProvider();
var agent = provider.GetRequiredService<IAgentService>();

return await agent.RunAsync(prompt);
