using System.Text;
using TestingReport.App.Models;

namespace TestingReport.App.Services;

public sealed class ReportSummaryBuilder
{
    public string BuildDailyDigest(IEnumerable<SalesReport> reports)
    {
        var orderedReports = reports
            .OrderByDescending(report => report.Revenue)
            .ThenBy(report => report.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (orderedReports.Length == 0)
        {
            return "No reports are available for today's digest.";
        }

        var totalRevenue = orderedReports.Sum(report => report.Revenue);
        var totalOpenItems = orderedReports.Sum(report => report.OpenItems);

        var builder = new StringBuilder();
        builder.AppendLine("Testing Report Daily Digest");
        builder.AppendLine($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        builder.AppendLine($"Reports: {orderedReports.Length}");
        builder.AppendLine($"Total revenue: {totalRevenue:C}");
        builder.AppendLine($"Open items: {totalOpenItems}");
        builder.AppendLine();

        foreach (var report in orderedReports)
        {
            builder.AppendLine($"- {report.Name} ({report.Owner})");
            builder.AppendLine($"  Revenue: {report.Revenue:C}");
            builder.AppendLine($"  Open items: {report.OpenItems}");
            builder.AppendLine($"  Snapshot: {report.SnapshotDate:yyyy-MM-dd}");
        }

        return builder.ToString().TrimEnd();
    }
}
