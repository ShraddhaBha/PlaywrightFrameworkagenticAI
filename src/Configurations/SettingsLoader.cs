using Microsoft.Extensions.Configuration;

namespace agenticAIFrameworkPlaywright.Configurations;

public static class SettingsLoader
{
	public static TestSettings Load()
	{
		var environment = Environment.GetEnvironmentVariable("TEST_ENV") ?? "local";
		var configuration = new ConfigurationBuilder()
			.SetBasePath(AppContext.BaseDirectory)
			.AddJsonFile("appsettings.json", optional: false)
			.AddJsonFile($"appsettings.{environment}.json", optional: true)
			.AddEnvironmentVariables()
			.Build();

		var settings = configuration.GetSection("TestSettings").Get<TestSettings>() ?? new TestSettings();
		settings.EnvironmentName = environment;
		return settings;
	}
}
