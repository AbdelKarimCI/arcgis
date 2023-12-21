namespace ArcGis.Billing.Api.Models;

public record Client(
    Guid Id,
    string Reference,
    string Name,
    string Email,
    string Phone,
    string Address);
