using System.Net.Http.Json;
using ArcGis.Desktop.Models;
using ArcGis.Desktop.Services.Dto;

namespace ArcGis.Desktop.Services;

public class RouteSimulationService
{
    private readonly HttpClient _httpClient;

    public RouteSimulationService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };
    }

    public async Task<IReadOnlyList<MapStop>> GetOptimizedRouteAsync(CancellationToken cancellationToken = default)
    {
        var payload = new OptimizeRouteRequestDto(
            Depot: new DeliveryStopDto("Dépôt Paris", new GeoCoordinateDto(48.8566, 2.3522)),
            Stops: new List<DeliveryStopDto>
            {
                new("Client Louvre", new GeoCoordinateDto(48.8606, 2.3376)),
                new("Client Nation", new GeoCoordinateDto(48.8485, 2.3951)),
                new("Client Courbevoie", new GeoCoordinateDto(48.8967, 2.2567))
            });

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/logistics/optimized-route", payload, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<OptimizeRouteResponseDto>(cancellationToken: cancellationToken);

            if (result?.OrderedStops is null)
            {
                return BuildFallback();
            }

            return result.OrderedStops
                .Select(step => new MapStop(step.Name, step.Location.Latitude, step.Location.Longitude, step.Order))
                .ToList();
        }
        catch
        {
            return BuildFallback();
        }
    }

    private static IReadOnlyList<MapStop> BuildFallback() => new List<MapStop>
    {
        new("Dépôt Paris", 48.8566, 2.3522, 1),
        new("Client Louvre", 48.8606, 2.3376, 2),
        new("Client Nation", 48.8485, 2.3951, 3),
        new("Client Courbevoie", 48.8967, 2.2567, 4),
        new("Dépôt Paris", 48.8566, 2.3522, 5)
    };
}
