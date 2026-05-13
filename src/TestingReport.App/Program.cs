using TestingReport.App.Models;
using TestingReport.App.Services;

var reports = new[]
{
    new SalesReport("Northwind Quarterly", "Finance", 124_500m, 9, new DateOnly(2026, 5, 13)),
    new SalesReport("Renewal Forecast", "Operations", 48_600m, 4, new DateOnly(2026, 5, 12)),
    new SalesReport("Partner Pipeline", "Sales", 73_250m, 6, new DateOnly(2026, 5, 13))
};

var summaryBuilder = new ReportSummaryBuilder();
var deliveryService = new ReportDeliveryService();
var subscribers = deliveryService.LoadSubscribers("data/subscribers.txt");

Console.WriteLine(summaryBuilder.BuildDailyDigest(reports));
Console.WriteLine();
Console.WriteLine($"Delivery endpoint: {deliveryService.GetDeliveryEndpoint()}");
Console.WriteLine($"Subscribers loaded: {subscribers.Count}");
