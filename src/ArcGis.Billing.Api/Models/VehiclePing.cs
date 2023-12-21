namespace ArcGis.Billing.Api.Models;

public record VehiclePing(
    Guid VehicleId,
    string Label,
    GeoCoordinate Position,
    DateTimeOffset Timestamp,
    double Heading,
    double SpeedKmh);
