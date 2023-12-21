using System.Net.Http.Json;
using System.Text.Json;
using ArcGis.Billing.Api.Dtos;
using ArcGis.Billing.Api.Models;
using System.Runtime.CompilerServices;

namespace ArcGis.Billing.Api.Services;

public class LogisticsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LogisticsService> _logger;
    private readonly JsonSerializerOptions _serializerOptions = new(JsonSerializerDefaults.Web);

    public LogisticsService(HttpClient httpClient, ILogger<LogisticsService> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        var baseUrl = configuration.GetValue<string>("ArcGis:RouteServiceUrl")
                     ?? "https://route-api.arcgis.com/arcgis/rest/services/World/Route/NAServer/Route_World/solve";
        _httpClient.BaseAddress = new Uri(baseUrl);
    }

    public async Task<OptimizeRouteResponse> OptimizeRouteAsync(OptimizeRouteRequest request, CancellationToken cancellationToken)
    {
        if (!request.Stops.Any())
        {
            throw new InvalidOperationException("A minimum of one stop is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ArcGisApiKey))
        {
            _logger.LogWarning("ArcGIS API key not provided. Falling back to greedy heuristic.");
            return OptimizeRouteLocally(request);
        }

        var payload = new Dictionary<string, string?>
        {
            ["f"] = "json",
            ["token"] = request.ArcGisApiKey,
            ["travelMode"] = request.TravelMode,
            ["stops"] = BuildStopsParameter(request),
            ["returnDirections"] = "true",
            ["returnRoutes"] = "true",
            ["outputLines"] = "esriNAOutputLineTrueShapeWithMeasures"
        };

        using var content = new FormUrlEncodedContent(payload!);

        try
        {
            using var response = await _httpClient.PostAsync("", content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var document = await response.Content.ReadFromJsonAsync<ArcGisRouteResponse>(_serializerOptions, cancellationToken);
            if (document?.Routes?.Features is { Count: > 0 } features)
            {
                var ordered = features[0].Attributes.GenerateOrderedSteps(request);
                return new OptimizeRouteResponse(
                    orderedStops: ordered,
                    TotalDistanceKm: features[0].Attributes.Total_Kilometers,
                    TotalDurationMinutes: features[0].Attributes.Total_Minutes,
                    ArcGisJobId: document?.SolveResult?.RouteName,
                    Diagnostics: document?.Messages?.Select(m => $"{m.Type}: {m.Description}").ToArray());
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ArcGIS route solving failed. Using local fallback.");
        }

        return OptimizeRouteLocally(request);
    }

    public async IAsyncEnumerable<VehiclePing> StreamVehiclePingsAsync(
        Guid vehicleId,
        GeoCoordinate start,
        GeoCoordinate end,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var random = new Random();
        var current = start;
        var step = 0;

        while (!cancellationToken.IsCancellationRequested && step < 60)
        {
            var heading = random.NextDouble() * 360;
            var speed = 20 + random.NextDouble() * 60;
            current = Interpolate(current, end, 0.05);
            yield return new VehiclePing(
                vehicleId,
                $"TRK-{vehicleId.ToString()[..8]}",
                current,
                DateTimeOffset.UtcNow,
                heading,
                speed);

            step++;
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
        }
    }

    private OptimizeRouteResponse OptimizeRouteLocally(OptimizeRouteRequest request)
    {
        var stops = new List<DeliveryStopDto>(request.Stops);
        var ordered = new List<RouteStep>();
        var current = request.Depot;
        var distance = 0.0;
        var duration = 0.0;
        var order = 1;

        while (stops.Count > 0)
        {
            var next = stops
                .Select(stop => new
                {
                    Stop = stop,
                    Distance = Haversine(current.Location, stop.Location)
                })
                .OrderBy(x => x.Distance)
                .First();

            distance += next.Distance;
            duration += (next.Distance / 50.0) * 60.0; // assume 50 km/h average

            ordered.Add(new RouteStep(
                next.Stop.Name,
                next.Stop.Location,
                order++,
                Math.Round(next.Distance, 2),
                Math.Round((next.Distance / 50.0) * 60.0, 1)));

            current = next.Stop;
            stops.Remove(next.Stop);
        }

        var returnDistance = Haversine(current.Location, request.Depot.Location);
        distance += returnDistance;
        duration += (returnDistance / 50.0) * 60.0;

        ordered.Add(new RouteStep(
            request.Depot.Name,
            request.Depot.Location,
            order,
            Math.Round(returnDistance, 2),
            Math.Round((returnDistance / 50.0) * 60.0, 1)));

        return new OptimizeRouteResponse(
            orderedStops: ordered,
            TotalDistanceKm: Math.Round(distance, 2),
            TotalDurationMinutes: Math.Round(duration, 1),
            ArcGisJobId: null,
            Diagnostics: new[] { "ArcGIS service non disponible - heuristique locale appliquée." });
    }

    private static string BuildStopsParameter(OptimizeRouteRequest request)
    {
        var allStops = new List<DeliveryStopDto> { request.Depot };
        allStops.AddRange(request.Stops);

        var features = allStops.Select(stop => new
        {
            geometry = new { x = stop.Location.Longitude, y = stop.Location.Latitude },
            attributes = new Dictionary<string, object?>
            {
                ["Name"] = stop.Name,
                ["PayloadKg"] = stop.PayloadKg,
                ["InvoiceId"] = stop.InvoiceId?.ToString()
            }
        });

        return JsonSerializer.Serialize(new { features }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    }

    private static GeoCoordinate Interpolate(GeoCoordinate a, GeoCoordinate b, double factor) =>
        new(
            a.Latitude + (b.Latitude - a.Latitude) * factor,
            a.Longitude + (b.Longitude - a.Longitude) * factor);

    private static double Haversine(GeoCoordinate origin, GeoCoordinate destination)
    {
        const double EarthRadiusKm = 6371.0;
        var dLat = DegreesToRadians(destination.Latitude - origin.Latitude);
        var dLon = DegreesToRadians(destination.Longitude - origin.Longitude);
        var lat1 = DegreesToRadians(origin.Latitude);
        var lat2 = DegreesToRadians(destination.Latitude);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Sin(dLon / 2) * Math.Sin(dLon / 2) * Math.Cos(lat1) * Math.Cos(lat2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    private static double DegreesToRadians(double angle) => Math.PI * angle / 180.0;

    private sealed record ArcGisRouteResponse(
        ArcGisSolveResult? SolveResult,
        ArcGisRouteCollection? Routes,
        IReadOnlyList<ArcGisMessage>? Messages);

    private sealed record ArcGisSolveResult(string? RouteName);

    private sealed record ArcGisRouteCollection(IReadOnlyList<ArcGisRouteFeature>? Features);

    private sealed record ArcGisRouteFeature(ArcGisRouteAttributes Attributes);

    private sealed record ArcGisRouteAttributes(
        double Total_Kilometers,
        double Total_Minutes,
        string? Name,
        IReadOnlyList<ArcGisDirection>? Directions)
    {
        public IReadOnlyList<RouteStep> GenerateOrderedSteps(OptimizeRouteRequest request)
        {
            var steps = new List<RouteStep>();
            var order = 1;
            if (Directions is not { Count: > 0 })
            {
                return steps;
            }

            foreach (var direction in Directions)
            {
                steps.Add(new RouteStep(
                    direction.Text ?? $"Étape {order}",
                    new GeoCoordinate(direction.Geometry?.Y ?? request.Depot.Location.Latitude,
                        direction.Geometry?.X ?? request.Depot.Location.Longitude),
                    order++,
                    Math.Round(direction.Length, 2),
                    Math.Round(direction.Duration, 1)));
            }

            return steps;
        }
    }

    private sealed record ArcGisDirection(
        string? Text,
        double Length,
        double Duration,
        ArcGisDirectionGeometry? Geometry);

    private sealed record ArcGisDirectionGeometry(double X, double Y);
}
