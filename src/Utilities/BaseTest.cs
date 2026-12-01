using agenticAIFrameworkPlaywright.Pages;

namespace agenticAIFrameworkPlaywright.Utilities;

public abstract class BaseTest : UiTestBase
{
	protected LoginPage LoginPage { get; private set; } = null!;

	protected virtual bool RequiresAuthentication => true;

	protected virtual string Username => string.Empty;

	protected virtual string Password => string.Empty;

	[SetUp]
	public async Task LoginOncePerTestCaseAsync()
	{
		LoginPage = new LoginPage(Page);

		if (!RequiresAuthentication || string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
			return;

		await LoginPage.OpenAsync();
		await LoginPage.LoginAsync(Username, Password);
	}

	protected virtual Task LogoutAsync() => LoginPage.LogoutAsync();

	[TearDown]
	public async Task LogoutAfterTestCaseAsync()
	{
		if (RequiresAuthentication && LoginPage is not null && LoginPage.IsAuthenticated)
			await LogoutAsync();
	}
}
