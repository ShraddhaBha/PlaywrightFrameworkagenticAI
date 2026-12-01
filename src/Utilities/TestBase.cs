using Microsoft.Extensions.DependencyInjection;
using agenticAIFrameworkPlaywright.Configurations;
using agenticAIFrameworkPlaywright.Drivers;

namespace agenticAIFrameworkPlaywright.Utilities;

public abstract class TestBase
{
	private IServiceScope? scope;
	private DateTimeOffset testStart;
	private string testId = string.Empty;

	protected TestSettings Settings => scope!.ServiceProvider.GetRequiredService<TestSettings>();

	[OneTimeSetUp]
	public async Task InitializeFrameworkAsync()
	{
		ReportWriter.Initialize(SettingsLoader.Load());
		await FrameworkRuntime.InitializeAsync();
	}

	[OneTimeTearDown]
	public Task DisposeFrameworkAsync() => FrameworkRuntime.DisposeAsync();

	[SetUp]
	public void SetUp()
	{
		testStart = DateTimeOffset.UtcNow;
		testId = TestContext.CurrentContext.Test.ID;
		ReportWriter.StartTest(testId, TestContext.CurrentContext.Test.Name, SettingsLoader.Load());
		scope = FrameworkRuntime.Services.CreateScope();
	}

	[TearDown]
	public void TearDown()
	{
		ReportWriter.CompleteTest(testId, TestContext.CurrentContext.Result.Outcome.Status.ToString(), TestContext.CurrentContext.Result.Message, DateTimeOffset.UtcNow - testStart);
		scope?.Dispose();
		scope = null;
	}

	protected string ReportTestId => testId;
}
