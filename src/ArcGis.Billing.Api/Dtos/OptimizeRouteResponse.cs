using ArcGis.Billing.Api.Models;

namespace ArcGis.Billing.Api.Dtos;

public record OptimizeRouteResponse(
    IReadOnlyList<RouteStep> OrderedStops,
    double TotalDistanceKm,
    double TotalDurationMinutes,
    string? ArcGisJobId,
    string[]? Diagnostics);

public record RouteStep(string Name, GeoCoordinate Location, int Order, double? DistanceFromPreviousKm, double? DurationFromPreviousMinutes);
