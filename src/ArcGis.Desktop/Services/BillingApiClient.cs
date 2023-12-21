using System.Net.Http.Json;
using ArcGis.Desktop.Models;

namespace ArcGis.Desktop.Services;

public class BillingApiClient
{
    private readonly HttpClient _httpClient;

    public BillingApiClient(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };
    }

    public async Task<IReadOnlyList<InvoiceSummary>> GetInvoicesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/invoices", cancellationToken);
            response.EnsureSuccessStatusCode();

            var invoices = await response.Content.ReadFromJsonAsync<List<InvoiceDto>>(cancellationToken: cancellationToken);
            if (invoices is null)
            {
                return Array.Empty<InvoiceSummary>();
            }

            return invoices.Select(i => new InvoiceSummary(
                i.InvoiceNumber,
                i.ClientId.ToString(),
                i.Total,
                i.Status,
                i.DueOn)).ToList();
        }
        catch
        {
            return GetFallbackInvoices();
        }
    }

    private static IReadOnlyList<InvoiceSummary> GetFallbackInvoices() => new List<InvoiceSummary>
    {
        new("INV-2024-0001", "CLI-0001", 3899.50m, "Sent", DateOnly.FromDateTime(DateTime.Today.AddDays(21))),
        new("INV-2024-0002", "CLI-0002", 899.99m, "Draft", DateOnly.FromDateTime(DateTime.Today.AddDays(14))),
        new("INV-2024-0003", "CLI-0003", 12509.25m, "Paid", DateOnly.FromDateTime(DateTime.Today.AddDays(-2)))
    };

    private sealed record InvoiceDto(
        Guid Id,
        Guid ClientId,
        string InvoiceNumber,
        DateOnly IssuedOn,
        DateOnly DueOn,
        string Status,
        decimal Subtotal,
        decimal Tax,
        decimal Total);
}
