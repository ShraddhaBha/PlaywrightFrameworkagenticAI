using System.Net;
using System.Text;

namespace agenticAIFrameworkPlaywright.Utilities;

public static class ReportWriter
{
	private static readonly object Sync = new();
	private static readonly string ReportPath = Path.Combine(AppContext.BaseDirectory, "TestResults", "report.html");
	private static readonly List<TestResult> Results = [];

	public static void Write(string testName, string status, string? message)
	{
		lock (Sync)
		{
			Results.Add(new TestResult(testName, status, message));
			Directory.CreateDirectory(Path.GetDirectoryName(ReportPath)!);
			using var writer = new StreamWriter(ReportPath, false, Encoding.UTF8);
			writer.WriteLine("<!doctype html>");
			writer.WriteLine("<html lang=\"en\"><head><meta charset=\"utf-8\"><title>Playwright Test Report</title>");
			writer.WriteLine("<style>body{font-family:Arial,sans-serif;margin:2rem;color:#24292f}table{border-collapse:collapse;width:100%}th,td{border:1px solid #d0d7de;padding:.6rem;text-align:left}th{background:#f6f8fa}.passed{color:#1a7f37}.failed{color:#cf222e}</style></head><body>");
			writer.WriteLine($"<h1>Playwright Test Report</h1><p>Generated: {DateTimeOffset.UtcNow:O}</p><p>Total: {Results.Count} | Passed: {Results.Count(result => result.Status.Equals("Passed", StringComparison.OrdinalIgnoreCase))} | Failed: {Results.Count(result => result.Status.Equals("Failed", StringComparison.OrdinalIgnoreCase))}</p>");
			writer.WriteLine("<table><thead><tr><th>Test</th><th>Status</th><th>Message</th></tr></thead><tbody>");
			foreach (var result in Results)
				writer.WriteLine($"<tr><td>{WebUtility.HtmlEncode(result.TestName)}</td><td class=\"{WebUtility.HtmlEncode(result.Status.ToLowerInvariant())}\">{WebUtility.HtmlEncode(result.Status)}</td><td>{WebUtility.HtmlEncode(result.Message)}</td></tr>");
			writer.WriteLine("</tbody></table></body></html>");
		}
	}

	private sealed record TestResult(string TestName, string Status, string? Message);
}
