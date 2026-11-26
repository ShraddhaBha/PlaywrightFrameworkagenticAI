namespace agenticAIFrameworkPlaywright.Configurations;

public sealed class TestSettings
{
	public string EnvironmentName { get; set; } = "local";
	public string BaseUrl { get; set; } = "https://playwright.dev";
	public string ApiBaseUrl { get; set; } = "https://playwright.dev";
	public bool Headless { get; set; } = true;
	public float ActionTimeoutMs { get; set; } = 30000;
	public float NavigationTimeoutMs { get; set; } = 30000;
}
