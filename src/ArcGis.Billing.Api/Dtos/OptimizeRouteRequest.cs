using System.ComponentModel.DataAnnotations;

namespace ArcGis.Billing.Api.Dtos;

public record OptimizeRouteRequest(
    [Required] DeliveryStopDto Depot,
    [Required, MinLength(1)] IReadOnlyList<DeliveryStopDto> Stops,
    string? TravelMode = "Driving",
    string? ArcGisApiKey = null);
