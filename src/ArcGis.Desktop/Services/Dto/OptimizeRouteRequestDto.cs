namespace ArcGis.Desktop.Services.Dto;

public record OptimizeRouteRequestDto(
    DeliveryStopDto Depot,
    IReadOnlyList<DeliveryStopDto> Stops,
    string TravelMode = "Driving");

public record DeliveryStopDto(
    string Name,
    GeoCoordinateDto Location,
    double? PayloadKg = null,
    Guid? InvoiceId = null);

public record GeoCoordinateDto(double Latitude, double Longitude);
