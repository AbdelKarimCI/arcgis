namespace ArcGis.Billing.Api.Models;

public record Invoice(
    Guid Id,
    Guid ClientId,
    string InvoiceNumber,
    DateOnly IssuedOn,
    DateOnly DueOn,
    InvoiceStatus Status,
    IReadOnlyList<InvoiceDetail> Details)
{
    public decimal Subtotal => Details.Sum(d => d.LineTotal);
    public decimal Tax => Math.Round(Subtotal * 0.2m, 2);
    public decimal Total => Subtotal + Tax;
}

public enum InvoiceStatus
{
    Draft,
    Sent,
    Paid,
    Overdue,
    Cancelled
}
