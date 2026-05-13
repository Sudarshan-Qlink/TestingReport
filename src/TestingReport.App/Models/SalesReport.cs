namespace TestingReport.App.Models;

public sealed record SalesReport(
    string Name,
    string Owner,
    decimal Revenue,
    int OpenItems,
    DateOnly SnapshotDate);
