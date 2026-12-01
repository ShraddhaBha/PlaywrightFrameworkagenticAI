using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using agenticAIFrameworkPlaywright.Configurations;

namespace agenticAIFrameworkPlaywright.Drivers;

public static class FrameworkRuntime
{
	private static IPlaywright? playwright;
	private static IBrowser? browser;

	public static IServiceProvider Services { get; private set; } = null!;
	public static string BrowserName { get; private set; } = "Chromium";
	public static string BrowserVersion { get; private set; } = "Unknown";

	public static async Task InitializeAsync()
	{
		if (Services is not null && browser is not null)
			return;

		var settings = SettingsLoader.Load();
		playwright = await Playwright.CreateAsync();
		browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = settings.Headless });
		BrowserName = browser.BrowserType.Name;
		BrowserVersion = browser.Version;
		Services = new ServiceCollection()
			.AddSingleton(settings)
			.AddSingleton(playwright)
			.AddSingleton(browser)
			.BuildServiceProvider();
	}

	public static async Task DisposeAsync()
	{
		if (browser is not null)
			await browser.CloseAsync();
		playwright?.Dispose();
		browser = null;
		Services = null!;
	}
}
