using Microsoft.Playwright;

namespace agenticAIFrameworkPlaywright.Pages;

public sealed class LoginPage(IPage page)
{
	public ILocator UsernameInput => page.GetByLabel("Username");

	public ILocator PasswordInput => page.GetByLabel("Password");

	public ILocator LoginButton => page.GetByRole(AriaRole.Button, new() { Name = "Login" });

	public ILocator AuthenticationError => page.GetByRole(AriaRole.Alert);

	public Task OpenAsync() => page.GotoAsync("/login");

	public async Task LoginAsync(string username, string password)
	{
		await UsernameInput.FillAsync(username);
		await PasswordInput.FillAsync(password);
		await LoginButton.ClickAsync();
	}
}
