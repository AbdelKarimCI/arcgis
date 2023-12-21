using System.Text.Json;
using ArcGis.ConsoleTools.Routing;

Console.WriteLine("=== ArcGIS Console Toolkit ===");
Console.WriteLine("Optimisation de tournée pour la livraison de factures.\n");

var depot = new DeliveryStop("Dépôt Paris", new GeoCoordinate(48.8566, 2.3522));
var stops = new List<DeliveryStop>
{
    new("Client Louvre", new GeoCoordinate(48.8606, 2.3376)),
    new("Client Nation", new GeoCoordinate(48.8485, 2.3951)),
    new("Client Courbevoie", new GeoCoordinate(48.8967, 2.2567)),
    new("Client La Défense", new GeoCoordinate(48.8924, 2.2369))
};

var apiKey = Environment.GetEnvironmentVariable("ARCGIS_API_KEY");
if (!string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Tentative d'appel du service ArcGIS Route...");
    try
    {
        var optimized = await ArcGisRouteSolver.TrySolveAsync(apiKey, depot, stops);
        if (optimized is not null)
        {
            PrintRoute(optimized);
            await File.WriteAllTextAsync("route-result.json", JsonSerializer.Serialize(optimized, new JsonSerializerOptions { WriteIndented = true }));
            return;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Impossible d'appeler ArcGIS Route: {ex.Message}");
        Console.ResetColor();
    }
}

Console.WriteLine("Utilisation de l'heuristique locale (ArcGIS API Key manquant ou service indisponible).");
var localResult = RouteOptimizer.Optimize(depot, stops);
PrintRoute(localResult);
await File.WriteAllTextAsync("route-result.json", JsonSerializer.Serialize(localResult, new JsonSerializerOptions { WriteIndented = true }));

static void PrintRoute(RouteResult result)
{
    Console.WriteLine($"\nDistance totale: {result.TotalDistanceKm:F2} km");
    Console.WriteLine($"Durée estimée: {result.TotalDurationMinutes:F1} minutes\n");

    var stepIndex = 1;
    foreach (var step in result.Steps)
    {
        Console.WriteLine($"{stepIndex++}. {step.Name} — Δdistance: {step.DistanceFromPreviousKm:F2} km ; Δdurée: {step.DurationFromPreviousMinutes:F1} min");
    }
}
