using System.Net;
using System.Text;

namespace agenticAIFrameworkPlaywright.Utilities;

public static class ReportWriter
{
	private static readonly object Sync = new();
	private static readonly string ReportPath = Path.Combine(AppContext.BaseDirectory, "TestResults", "report.html");

	public static void Write(string testName, string status, string? message)
	{
		lock (Sync)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(ReportPath)!);
			var isNew = !File.Exists(ReportPath);
			using var writer = new StreamWriter(ReportPath, true, Encoding.UTF8);
			if (isNew)
				writer.WriteLine("<html><body><h1>Playwright Test Report</h1><table><tr><th>Test</th><th>Status</th><th>Message</th></tr>");
			writer.WriteLine($"<tr><td>{WebUtility.HtmlEncode(testName)}</td><td>{WebUtility.HtmlEncode(status)}</td><td>{WebUtility.HtmlEncode(message)}</td></tr>");
		}
	}
}
