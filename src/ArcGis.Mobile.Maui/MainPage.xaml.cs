using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using ArcGis.Mobile.Maui.Models;
using ArcGis.Mobile.Maui.ViewModels;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.UI;
using Microsoft.Maui.Controls;

namespace ArcGis.Mobile.Maui;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;
    private readonly GraphicsOverlay _routeOverlay = new();
    private readonly GraphicsOverlay _stopOverlay = new();

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

        RouteMapView.Map = new Map(BasemapStyle.ArcGISStreets);
        RouteMapView.GraphicsOverlays.Add(_routeOverlay);
        RouteMapView.GraphicsOverlays.Add(_stopOverlay);

        _viewModel.Stops.CollectionChanged += OnStopsChanged;
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        await _viewModel.InitializeAsync();
        DrawRoute(_viewModel.Stops);
    }

    private void OnStopsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (sender is IEnumerable<RouteStop> stops)
        {
            DrawRoute(stops);
        }
    }

    private void DrawRoute(IEnumerable<RouteStop> stops)
    {
        _routeOverlay.Graphics.Clear();
        _stopOverlay.Graphics.Clear();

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

            _stopOverlay.Graphics.Add(new Graphic(point, symbol)
            {
                Attributes =
                {
                    ["Name"] = stop.Name,
                    ["Order"] = stop.Order
                }
            });
        }

        var builder = new PolylineBuilder(SpatialReferences.Wgs84);
        foreach (var stop in orderedStops)
        {
            builder.AddPoint(stop.Longitude, stop.Latitude);
        }

        _routeOverlay.Graphics.Add(new Graphic(builder.ToGeometry(), new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.FromArgb(2, 128, 144), 3)));
    }
}
