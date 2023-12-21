namespace ArcGis.Billing.Api.Models;

public record InvoiceDetail(
    Guid Id,
    Guid InvoiceId,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice)
{
    public decimal LineTotal => Quantity * UnitPrice;
}
