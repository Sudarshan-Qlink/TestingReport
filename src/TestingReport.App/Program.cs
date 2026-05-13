using TestingReport.App.Models;
using TestingReport.App.Services;

var reports = new[]
{
    new SalesReport("Northwind Quarterly", "Finance", 124_500m, 9, new DateOnly(2026, 5, 13)),
    new SalesReport("Renewal Forecast", "Operations", 48_600m, 4, new DateOnly(2026, 5, 12)),
    new SalesReport("Partner Pipeline", "Sales", 73_250m, 6, new DateOnly(2026, 5, 13))
};

var summaryBuilder = new ReportSummaryBuilder();
Console.WriteLine(summaryBuilder.BuildDailyDigest(reports));
