using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
Directory.SetCurrentDirectory(projectRoot);

if (args.Length < 2 || args[0] != "-p")
{
	throw new Exception("Usage: program -p <prompt>");
}

var prompt = args[1];

if (string.IsNullOrEmpty(prompt))
{
	throw new Exception("Prompt must not be empty");
}

// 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
var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
var baseUrl = Environment.GetEnvironmentVariable("OPENROUTER_BASE_URL") ?? "https://openrouter.ai/api/v1";

Console.WriteLine($"URL: {baseUrl}");

if (string.IsNullOrEmpty(apiKey))
{
	throw new Exception("OPENROUTER_API_KEY is not set");
}

var client = new ChatClient
	(model: "anthropic/claude-haiku-4.5", credential: new ApiKeyCredential(apiKey), options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) });

var readFunctionTool = ChatTool.CreateFunctionTool
(
	functionName: "Read",
	functionDescription: "Read and return the contets of a file",
	functionParameters: BinaryData.FromObjectAsJson
	(
		new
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
		}
	)
);

var chatCompleteOptions = new ChatCompletionOptions();
chatCompleteOptions.Tools.Add(readFunctionTool);

// ChatToolCall
ChatCompletion response = client.CompleteChat([new UserChatMessage(prompt)], chatCompleteOptions);

if (response.Content == null || response.Content.Count == 0)
{
	var toolCall = response.ToolCalls[0];
	var functionName = toolCall.FunctionName;
	var arguments = toolCall.FunctionArguments;

	if (functionName == "Read")
	{
		var argumentsDict = arguments.ToObjectFromJson<Dictionary<string, string>>();
		var filePath = argumentsDict["file_path"];
		var fileName = Path.GetFileName(filePath);
		var foundFile = Directory.EnumerateFiles(projectRoot, fileName, SearchOption.AllDirectories).FirstOrDefault();

		if (foundFile == null)
		{
			Console.Error.WriteLine($"File not found: {filePath}");
			return 1;
		}

		var fileContents = File.ReadAllText(foundFile);
		Console.WriteLine(fileContents);
	}

	// Finish the program below here
	return 0;
}
else
{
	Console.Error.WriteLine("Logs from your program will appear here!");
	Console.Write(response.Content[0].Text);
	return 0;
}
