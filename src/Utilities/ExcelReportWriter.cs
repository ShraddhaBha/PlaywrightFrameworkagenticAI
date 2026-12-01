using System.Globalization;
using System.Text;

namespace agenticAIFrameworkPlaywright.Utilities;

public sealed class ExcelReportWriter
{
	private readonly List<ExcelReportRow> rows = [];

	public void Add(string testName, string status, string? message, TimeSpan duration)
	{
		rows.Add(new ExcelReportRow(testName, status, message ?? string.Empty, duration));
	}

	public void Save(string filePath)
	{
		var directory = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrWhiteSpace(directory))
			Directory.CreateDirectory(directory);

		var builder = new StringBuilder();
		builder.AppendLine("Test Name,Status,Message,Duration (ms)");
		foreach (var row in rows)
			builder.AppendLine(string.Join(',', Quote(row.TestName), Quote(row.Status), Quote(row.Message), row.Duration.TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture)));

		File.WriteAllText(filePath, builder.ToString());
	}

	private static string Quote(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}

public sealed record ExcelReportRow(string TestName, string Status, string Message, TimeSpan Duration);
