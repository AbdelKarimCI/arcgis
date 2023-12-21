using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArcGis.Desktop.Models;
using ArcGis.Desktop.Services;

namespace ArcGis.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly BillingApiClient _billingApiClient;
    private readonly RouteSimulationService _routeSimulationService;

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _status = "Prêt";

    public ObservableCollection<InvoiceSummary> Invoices { get; } = new();
    public ObservableCollection<MapStop> RouteStops { get; } = new();

    public MainViewModel()
    {
        _billingApiClient = new BillingApiClient();
        _routeSimulationService = new RouteSimulationService();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            IsBusy = true;
            Status = "Chargement des données...";

            Invoices.Clear();
            RouteStops.Clear();

            var invoices = await _billingApiClient.GetInvoicesAsync();
            foreach (var invoice in invoices)
            {
                Invoices.Add(invoice);
            }

            Status = "Calcul de l'itinéraire optimisé...";
            var route = await _routeSimulationService.GetOptimizedRouteAsync();
            foreach (var stop in route.OrderBy(s => s.Order))
            {
                RouteStops.Add(stop);
            }

            Status = "Données actualisées.";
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

    public Task InitializeAsync() => RefreshAsync();
}
