using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using ArcGis.Desktop.Models;
using ArcGis.Desktop.ViewModels;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.UI.Controls;

namespace ArcGis.Desktop;

public partial class MainWindow : Window
{
    private readonly GraphicsOverlay _routeOverlay = new() { Id = "route" };
    private readonly GraphicsOverlay _stopsOverlay = new() { Id = "stops" };

    public MainWindow()
    {
        InitializeComponent();
        RouteMapView.GraphicsOverlays.Add(_routeOverlay);
        RouteMapView.GraphicsOverlays.Add(_stopsOverlay);

        if (DataContext is MainViewModel viewModel)
        {
            viewModel.RouteStops.CollectionChanged += OnRouteStopsChanged;
        }

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            await viewModel.InitializeAsync();
        }
        await RouteMapView.SetViewpointAsync(new Viewpoint(48.8566, 2.3522, 70000));
    }

    private void OnRouteStopsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (sender is not IEnumerable<MapStop> stops)
        {
            return;
        }

        DrawRoute(stops);
    }

    private void DrawRoute(IEnumerable<MapStop> stops)
    {
        _routeOverlay.Graphics.Clear();
        _stopsOverlay.Graphics.Clear();

        var orderedStops = stops.OrderBy(s => s.Order).ToList();
        if (orderedStops.Count == 0)
        {
            return;
        }

        foreach (var stop in orderedStops)
        {
            var point = new MapPoint(stop.Longitude, stop.Latitude, SpatialReferences.Wgs84);
            var symbol = stop.Order == 1 || stop.Order == orderedStops.Count
                ? new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.FromArgb(2, 128, 144), 12)
                : new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.FromArgb(247, 184, 1), 10);

            _stopsOverlay.Graphics.Add(new Graphic(point, symbol)
            {
                Attributes =
                {
                    ["Name"] = stop.Name,
                    ["Order"] = stop.Order
                }
            });
        }

        var polyline = new PolylineBuilder(SpatialReferences.Wgs84);
        foreach (var stop in orderedStops)
        {
            polyline.AddPoint(stop.Longitude, stop.Latitude);
        }

        _routeOverlay.Graphics.Add(new Graphic(polyline.ToGeometry(),
            new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.FromArgb(2, 128, 144), 3)));
    }

    private void OnExitClick(object sender, RoutedEventArgs e) => Close();
}
