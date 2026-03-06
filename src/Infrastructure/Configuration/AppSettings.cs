namespace CodeCrafters.ClaudeCode.Infrastructure.Configuration;

public class AppSettings
{
	public string ApiKey { get; }
	public string BaseUrl { get; }

	public AppSettings()
	{
		ApiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY")
			?? throw new Exception("OPENROUTER_API_KEY is not set");
		BaseUrl = Environment.GetEnvironmentVariable("OPENROUTER_BASE_URL") ?? "https://openrouter.ai/api/v1";
	}
}
