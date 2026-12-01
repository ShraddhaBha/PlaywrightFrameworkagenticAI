using System.Collections.Concurrent;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using agenticAIFrameworkPlaywright.Configurations;
using agenticAIFrameworkPlaywright.Drivers;

namespace agenticAIFrameworkPlaywright.Utilities;

public static class ReportWriter
{
	private static readonly object Sync = new();
	private static readonly ConcurrentDictionary<string, ExtentTest> Tests = new();
	private static ExtentReports? report;
	private static string ReportDirectory => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "reports", "html"));
	private static string ReportPath => Path.Combine(ReportDirectory, "index.html");

	public static void Initialize(TestSettings settings)
	{
		lock (Sync)
			EnsureReport(settings);
	}

	public static string StartTest(string testId, string testName, TestSettings settings)
	{
		lock (Sync)
		{
			EnsureReport(settings);
			var test = report!.CreateTest(testName);
			foreach (var category in GetCategories())
				test.AssignCategory(category);
			test.AssignDevice(FrameworkRuntime.BrowserName);
			Tests[testId] = test;
			return testId;
		}
	}

	public static void CompleteTest(string testId, string status, string? message, TimeSpan duration)
	{
		lock (Sync)
		{
			if (!Tests.TryRemove(testId, out var test))
				return;

			var log = $"Execution time: {duration.TotalMilliseconds:N0} ms";
			if (!string.IsNullOrWhiteSpace(message))
				log += $" | {message}";

			switch (status.ToLowerInvariant())
			{
				case "passed":
					test.Pass(log);
					break;
				case "skipped":
					test.Skip(log);
					break;
				default:
					test.Fail(log);
					break;
			}

			report?.Flush();
		}
	}

	public static async Task CaptureScreenshotAsync(string testId, IPage page)
	{
		if (!Tests.TryGetValue(testId, out var test))
			return;

		var screenshotDirectory = Path.Combine(ReportDirectory, "screenshots");
		Directory.CreateDirectory(screenshotDirectory);
		var screenshotPath = Path.Combine(screenshotDirectory, $"{SanitizeFileName(TestContext.CurrentContext.Test.Name)}-{DateTime.UtcNow:yyyyMMddHHmmssfff}.png");
		await page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = true });
		lock (Sync)
			test.AddScreenCaptureFromPath(Path.GetRelativePath(ReportDirectory, screenshotPath), "Playwright page screenshot");
	}

	private static void EnsureReport(TestSettings settings)
	{
		if (report is not null)
			return;

		Directory.CreateDirectory(ReportDirectory);
		var reporter = new ExtentSparkReporter(ReportPath);
		report = new ExtentReports();
		report.AttachReporter(reporter);
		report.AddSystemInfo("Environment", settings.EnvironmentName);
		report.AddSystemInfo("Base URL", settings.BaseUrl);
		report.AddSystemInfo("Browser", FrameworkRuntime.BrowserName);
		report.AddSystemInfo("Browser Version", FrameworkRuntime.BrowserVersion);
		report.AddSystemInfo("OS", Environment.OSVersion.ToString());
		report.AddSystemInfo("Runtime", System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
		report.AddSystemInfo("Machine", Environment.MachineName);
	}

	private static IEnumerable<string> GetCategories() =>
		TestContext.CurrentContext.Test.Properties["Category"]?.Select(value => value?.ToString() ?? "Uncategorized")
		?? ["Uncategorized"];

	private static string SanitizeFileName(string value) => string.Join("_", value.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
}