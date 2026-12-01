using agenticAIFrameworkPlaywright.Pages;
using agenticAIFrameworkPlaywright.Utilities;

namespace agenticAIFrameworkPlaywright.Tests;

[TestFixture]
public sealed class ApplicationTestSkeleton : BaseTest
{
	protected override string Username => Environment.GetEnvironmentVariable("TEST_USERNAME") ?? string.Empty;

	protected override string Password => Environment.GetEnvironmentVariable("TEST_PASSWORD") ?? string.Empty;

	[Test]
	[Category("Application")]
	public async Task Replace_with_manual_test_case_name()
	{
		var homePage = new PlaywrightHomePage(Page);
		await homePage.OpenAsync();

		// Add application page objects and test steps here.
		Assert.That(await homePage.GetStartedLink.IsVisibleAsync(), Is.True);
	}
}
