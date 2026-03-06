using CodeCrafters.ClaudeCode.Domain.Tools;

namespace CodeCrafters.ClaudeCode.Infrastructure.Tools;

public class ReadFileTool(string projectRoot) : IAgentTool
{
	public string Name => "Read";
	public string Description => "Read and return the contents of a file";
	public object Parameters => new
	{
		type = "object",
		properties = new
		{
			file_path = new
			{
				type = "string",
				description = "The path to the file to read"
			}
		},
		required = new[] { "file_path" }
	};

	public Task<string> ExecuteAsync(Dictionary<string, string> arguments)
	{
		var filePath = arguments["file_path"];
		var fileName = Path.GetFileName(filePath);
		var foundFile = Directory.EnumerateFiles(projectRoot, fileName, SearchOption.AllDirectories).FirstOrDefault();

		if (foundFile is null)
			throw new FileNotFoundException($"File not found: {filePath}");

		return Task.FromResult(File.ReadAllText(foundFile));
	}
}
