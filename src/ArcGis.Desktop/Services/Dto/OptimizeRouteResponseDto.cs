namespace ArcGis.Desktop.Services.Dto;

public record OptimizeRouteResponseDto(
    IReadOnlyList<RouteStepDto> OrderedStops,
    double TotalDistanceKm,
    double TotalDurationMinutes);

public record RouteStepDto(
    string Name,
    GeoCoordinateDto Location,
    int Order,
    double? DistanceFromPreviousKm,
    double? DurationFromPreviousMinutes);
