using System.Net.Http.Json;
using System.Text.Json;

namespace ArcGis.ConsoleTools.Routing;

public static class ArcGisRouteSolver
{
    private static readonly Uri Endpoint = new("https://route-api.arcgis.com/arcgis/rest/services/World/Route/NAServer/Route_World/solve");

    public static async Task<RouteResult?> TrySolveAsync(string apiKey, DeliveryStop depot, IReadOnlyCollection<DeliveryStop> stops, CancellationToken cancellationToken = default)
    {
        using var http = new HttpClient { BaseAddress = Endpoint };

        var payload = new Dictionary<string, string?>
        {
            ["f"] = "json",
            ["token"] = apiKey,
            ["travelMode"] = "Driving",
            ["stops"] = BuildStopsParameter(depot, stops),
            ["returnDirections"] = "true",
            ["returnRoutes"] = "true"
        };

        using var content = new FormUrlEncodedContent(payload!);
        using var response = await http.PostAsync("", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var document = await response.Content.ReadFromJsonAsync<ArcGisRouteResponse>(cancellationToken: cancellationToken);
        if (document?.Routes?.Features is not { Count: > 0 } features)
        {
            return null;
        }

        var directions = features[0].Attributes.Directions;
        if (directions is null)
        {
            return null;
        }

        var steps = new List<RouteStep>();
        foreach (var direction in directions)
        {
            steps.Add(new RouteStep(
                direction.Text ?? "Étape",
                new GeoCoordinate(direction.Geometry?.Y ?? depot.Location.Latitude, direction.Geometry?.X ?? depot.Location.Longitude),
                direction.Length,
                direction.Duration));
        }

        return new RouteResult(
            steps,
            features[0].Attributes.Total_Kilometers,
            features[0].Attributes.Total_Minutes);
    }

    private static string BuildStopsParameter(DeliveryStop depot, IReadOnlyCollection<DeliveryStop> stops)
    {
        var allStops = new List<DeliveryStop> { depot };
        allStops.AddRange(stops);

        var features = allStops.Select(stop => new
        {
            geometry = new { x = stop.Location.Longitude, y = stop.Location.Latitude },
            attributes = new Dictionary<string, object?>
            {
                ["Name"] = stop.Name
            }
        });

        return JsonSerializer.Serialize(new { features }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    }

    private sealed record ArcGisRouteResponse(ArcGisRouteCollection? Routes);
    private sealed record ArcGisRouteCollection(IReadOnlyList<ArcGisRouteFeature>? Features);
    private sealed record ArcGisRouteFeature(ArcGisRouteAttributes Attributes);

    private sealed record ArcGisRouteAttributes(
        double Total_Kilometers,
        double Total_Minutes,
        IReadOnlyList<ArcGisDirection>? Directions);

    private sealed record ArcGisDirection(
        string? Text,
        double Length,
        double Duration,
        ArcGisDirectionGeometry? Geometry);

    private sealed record ArcGisDirectionGeometry(double X, double Y);
}
