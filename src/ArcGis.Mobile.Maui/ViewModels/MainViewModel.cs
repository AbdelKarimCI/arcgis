using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Json;
using ArcGis.Mobile.Maui.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ArcGis.Mobile.Maui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly HttpClient _httpClient;

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _status = "Pret";

    public ObservableCollection<InvoiceSummary> Invoices { get; } = new();
    public ObservableCollection<RouteStop> Stops { get; } = new();

    public MainViewModel()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
    }

    [RelayCommand]
    public async Task InitializeAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            Status = "Chargement des donnees";

            Invoices.Clear();
            Stops.Clear();

            var invoices = await LoadInvoicesAsync();
            foreach (var invoice in invoices)
            {
                Invoices.Add(invoice);
            }

            Status = "Calcul de l'itineraire";
            var route = await LoadRouteAsync();
            foreach (var stop in route.OrderBy(s => s.Order))
            {
                Stops.Add(stop);
            }

            Status = "Synchronisation terminee";
        }
        catch (Exception ex)
        {
            Status = $"Erreur: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task<IReadOnlyList<InvoiceSummary>> LoadInvoicesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/invoices");
            response.EnsureSuccessStatusCode();
            var invoices = await response.Content.ReadFromJsonAsync<List<InvoiceDto>>();
            if (invoices is null)
            {
                return Array.Empty<InvoiceSummary>();
            }

            return invoices.Select(i => new InvoiceSummary(i.InvoiceNumber, i.ClientId.ToString(), i.Total, i.Status, i.DueOn)).ToList();
        }
        catch
        {
            return new List<InvoiceSummary>
            {
                new("INV-2024-0001", "CLI-0001", 1250.90m, "Sent", DateOnly.FromDateTime(DateTime.Today.AddDays(21))),
                new("INV-2024-0002", "CLI-0002", 890.00m, "Draft", DateOnly.FromDateTime(DateTime.Today.AddDays(14)))
            };
        }
    }

    private async Task<IReadOnlyList<RouteStop>> LoadRouteAsync()
    {
        var payload = new OptimizeRouteRequestDto(
            new DeliveryStopDto("Depot Paris", new GeoCoordinateDto(48.8566, 2.3522)),
            new List<DeliveryStopDto>
            {
                new("Client Louvre", new GeoCoordinateDto(48.8606, 2.3376)),
                new("Client Nation", new GeoCoordinateDto(48.8485, 2.3951)),
                new("Client Courbevoie", new GeoCoordinateDto(48.8967, 2.2567))
            });

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/logistics/optimized-route", payload);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<OptimizeRouteResponseDto>();
            if (result?.OrderedStops is null)
            {
                return FallbackRoute();
            }

            return result.OrderedStops.Select(stop => new RouteStop(stop.Name, stop.Location.Latitude, stop.Location.Longitude, stop.Order)).ToList();
        }
        catch
        {
            return FallbackRoute();
        }
    }

    private static IReadOnlyList<RouteStop> FallbackRoute() => new List<RouteStop>
    {
        new("Depot Paris", 48.8566, 2.3522, 1),
        new("Client Louvre", 48.8606, 2.3376, 2),
        new("Client Nation", 48.8485, 2.3951, 3),
        new("Client Courbevoie", 48.8967, 2.2567, 4),
        new("Retour depot", 48.8566, 2.3522, 5)
    };

    private record InvoiceDto(Guid Id, Guid ClientId, string InvoiceNumber, DateOnly IssuedOn, DateOnly DueOn, string Status, decimal Total);
    private record OptimizeRouteRequestDto(DeliveryStopDto Depot, IReadOnlyList<DeliveryStopDto> Stops);
    private record DeliveryStopDto(string Name, GeoCoordinateDto Location);
    private record GeoCoordinateDto(double Latitude, double Longitude);
    private record OptimizeRouteResponseDto(IReadOnlyList<RouteStepDto> OrderedStops);
    private record RouteStepDto(string Name, GeoCoordinateDto Location, int Order);
}
