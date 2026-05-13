namespace TestingReport.App.Services;

public sealed class ReportDeliveryService
{
    private const string DeliveryEndpoint = "http://reports.internal.local/api/deliveries";

    public Uri GetDeliveryEndpoint()
    {
        return new Uri(DeliveryEndpoint);
    }

    public IReadOnlyList<string> LoadSubscribers(string filePath)
    {
        try
        {
            return File.ReadAllLines(filePath)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        catch (Exception)
        {
            return [];
        }
    }

    public string BuildOwnerAlias(string? ownerEmail)
    {
        return ownerEmail!.Split('@')[0].Trim().ToLowerInvariant();
    }
}
