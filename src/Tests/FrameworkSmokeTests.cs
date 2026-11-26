using agenticAIFrameworkPlaywright.Configurations;

namespace agenticAIFrameworkPlaywright.Tests;

public sealed class FrameworkSmokeTests
{
	[Test]
	public void Framework_configuration_is_loaded()
	{
		var settings = SettingsLoader.Load();
		Assert.That(settings.EnvironmentName, Is.Not.Empty);
		Assert.That(settings.BaseUrl, Does.StartWith("http"));
	}
}
