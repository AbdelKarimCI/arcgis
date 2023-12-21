namespace ArcGis.ConsoleTools.Routing;

public record RouteResult(
    IReadOnlyList<RouteStep> Steps,
    double TotalDistanceKm,
    double TotalDurationMinutes);

public record RouteStep(
    string Name,
    GeoCoordinate Location,
    double DistanceFromPreviousKm,
    double DurationFromPreviousMinutes);
