using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using agenticAIFrameworkPlaywright.Configurations;
using agenticAIFrameworkPlaywright.Drivers;

namespace agenticAIFrameworkPlaywright.Utilities;

public abstract class ApiTestBase : TestBase
{
	protected IAPIRequestContext Api { get; private set; } = null!;

	[SetUp]
	public async Task CreateApiContextAsync()
	{
		var settings = FrameworkRuntime.Services.GetRequiredService<TestSettings>();
		Api = await FrameworkRuntime.Services.GetRequiredService<IPlaywright>().APIRequest.NewContextAsync(new APIRequestNewContextOptions { BaseURL = settings.ApiBaseUrl });
	}

	[TearDown]
	public async Task CloseApiContextAsync()
	{
		if (Api is not null)
			await Api.DisposeAsync();
	}
}
