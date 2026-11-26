using Microsoft.Extensions.DependencyInjection;
using agenticAIFrameworkPlaywright.Configurations;
using agenticAIFrameworkPlaywright.Drivers;

namespace agenticAIFrameworkPlaywright.Utilities;

public abstract class TestBase
{
	private IServiceScope? scope;

	protected TestSettings Settings => scope!.ServiceProvider.GetRequiredService<TestSettings>();

	[OneTimeSetUp]
	public Task InitializeFrameworkAsync() => FrameworkRuntime.InitializeAsync();

	[OneTimeTearDown]
	public Task DisposeFrameworkAsync() => FrameworkRuntime.DisposeAsync();

	[SetUp]
	public void SetUp() => scope = FrameworkRuntime.Services.CreateScope();

	[TearDown]
	public void TearDown()
	{
		ReportWriter.Write(TestContext.CurrentContext.Test.Name, TestContext.CurrentContext.Result.Outcome.Status.ToString(), TestContext.CurrentContext.Result.Message);
		scope?.Dispose();
		scope = null;
	}
}
