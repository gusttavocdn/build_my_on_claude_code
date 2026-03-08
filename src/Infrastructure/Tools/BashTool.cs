using System.Diagnostics;
using System.Runtime.InteropServices;
using CodeCrafters.ClaudeCode.Domain.Tools;

namespace CodeCrafters.ClaudeCode.Infrastructure.Tools;

public class BashTool : IAgentTool
{
	public string Name => "Bash";
	public string Description => "Execute a shell command";

	public object Parameters => new
	{
		type = "object",
		properties = new
		{
			command = new
			{
				type = "string",
				description = "The command to execute"
			}
		},
		required = new[] { "command" }
	};

	public async Task<string> ExecuteAsync(Dictionary<string, string> arguments)
	{
		var (shell, flag) = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? ("cmd.exe", "/c") : ("/bin/sh", "-c");

		var command = arguments["command"];

		var process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = shell,
				Arguments = $"{flag} \"{command.Replace("\"", "\\\"")}\"",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			}
		};


		try
		{
			process.Start();
			var output = await process.StandardOutput.ReadToEndAsync();
			var error = await process.StandardError.ReadToEndAsync();

			await process.WaitForExitAsync();

			return string.IsNullOrEmpty(error) ? output : output + error;
		}
		catch (Exception ex)
		{
			return ex.ToString();
		}
	}
}