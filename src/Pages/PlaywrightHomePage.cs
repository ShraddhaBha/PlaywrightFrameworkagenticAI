using Microsoft.Playwright;

namespace agenticAIFrameworkPlaywright.Pages;

public sealed class PlaywrightHomePage(IPage page) : IApplicationPage
{
	public IPage Page => page;

	public Task OpenAsync() => page.GotoAsync("/");

	public ILocator GetStartedLink => page.GetByRole(AriaRole.Link, new() { Name = "Get started" });
}
