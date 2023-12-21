namespace ArcGis.Billing.Api.Models;

public record Product(
    Guid Id,
    string Sku,
    string Name,
    decimal UnitPrice,
    double WeightKg);
