using Microsoft.Playwright;

namespace agenticAIFrameworkPlaywright.Pages;

public sealed class LoginPage(IPage page) : IApplicationPage
{
	public IPage Page => page;

	public bool IsAuthenticated { get; private set; }

	public ILocator UsernameInput => page.GetByLabel("Username");

	public ILocator PasswordInput => page.GetByLabel("Password");

	public ILocator LoginButton => page.GetByRole(AriaRole.Button, new() { Name = "Login" });

	public ILocator LogoutButton => page.GetByRole(AriaRole.Button, new() { Name = "Logout" });

	public ILocator AuthenticationError => page.GetByRole(AriaRole.Alert);

	public Task OpenAsync() => page.GotoAsync("/login");

	public async Task LoginAsync(string username, string password)
	{
		await UsernameInput.FillAsync(username);
		await PasswordInput.FillAsync(password);
		await LoginButton.ClickAsync();
		IsAuthenticated = true;
	}

	public async Task LogoutAsync()
	{
		if (!IsAuthenticated || !await LogoutButton.IsVisibleAsync())
			return;

		await LogoutButton.ClickAsync();
		IsAuthenticated = false;
	}
}
