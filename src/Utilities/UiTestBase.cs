using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using agenticAIFrameworkPlaywright.Configurations;
using agenticAIFrameworkPlaywright.Drivers;

namespace agenticAIFrameworkPlaywright.Utilities;

public abstract class UiTestBase : TestBase
{
	protected IPage Page { get; private set; } = null!;

	[SetUp]
	public async Task CreatePageAsync()
	{
		var browser = FrameworkRuntime.Services.GetRequiredService<IBrowser>();
		var settings = FrameworkRuntime.Services.GetRequiredService<TestSettings>();
		var context = await browser.NewContextAsync(new BrowserNewContextOptions { BaseURL = settings.BaseUrl });
		Page = await context.NewPageAsync();
		Page.SetDefaultTimeout(settings.ActionTimeoutMs);
		Page.SetDefaultNavigationTimeout(settings.NavigationTimeoutMs);
	}

	[TearDown]
	public async Task ClosePageAsync()
	{
		if (Page is not null && TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
			await ReportWriter.CaptureScreenshotAsync(ReportTestId, Page);
		if (Page is not null)
			await Page.Context.CloseAsync();
	}
}
