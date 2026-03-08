using CodeCrafters.ClaudeCode.Domain.Tools;

namespace CodeCrafters.ClaudeCode.Infrastructure.Tools
{
	public class WriteTool(string projectRoot) : IAgentTool
	{
		public string Name => "Write";
		public string Description => "Write content to a file";

		public object Parameters => new
		{
			type = "object",
			properties = new
			{
				file_path = new
				{
					type = "string",
					description = "The path to the file to write to"
				},
				content = new
				{
					type = "string",
					description = "The content to write to the file"
				}
			},
			required = new[] { "file_path", "content" }
		};

		public Task<string> ExecuteAsync(Dictionary<string, string> arguments)
		{
			var filePath = arguments["file_path"];
			var content = arguments["content"];
			var fileName = Path.GetFileName(filePath);
			var file = Directory.EnumerateFiles(projectRoot, fileName, SearchOption.AllDirectories).FirstOrDefault();

			if (file is null)
			{
				File.Create(filePath).DisposeAsync();
				file = filePath;
			}

			File.WriteAllText(file, content);
			return Task.FromResult($"Content written to {file}");
		}
	}
}