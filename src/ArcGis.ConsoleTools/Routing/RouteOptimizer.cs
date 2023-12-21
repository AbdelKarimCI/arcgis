namespace ArcGis.ConsoleTools.Routing;

public static class RouteOptimizer
{
    public static RouteResult Optimize(DeliveryStop depot, IReadOnlyCollection<DeliveryStop> stops)
    {
        if (stops.Count == 0)
        {
            return new RouteResult(new List<RouteStep>(), 0, 0);
        }

        var remaining = new List<DeliveryStop>(stops);
        var ordered = new List<RouteStep>();
        var current = depot;
        var totalDistance = 0.0;
        var totalDuration = 0.0;

        while (remaining.Count > 0)
        {
            var next = remaining
                .Select(stop => new
                {
                    Stop = stop,
                    Distance = Haversine(current.Location, stop.Location)
                })
                .OrderBy(x => x.Distance)
                .First();

            var duration = ToDurationMinutes(next.Distance);

            ordered.Add(new RouteStep(next.Stop.Name, next.Stop.Location, next.Distance, duration));

            totalDistance += next.Distance;
            totalDuration += duration;
            current = next.Stop;
            remaining.Remove(next.Stop);
        }

        var backDistance = Haversine(current.Location, depot.Location);
        var backDuration = ToDurationMinutes(backDistance);
        ordered.Add(new RouteStep(depot.Name, depot.Location, backDistance, backDuration));
        totalDistance += backDistance;
        totalDuration += backDuration;

        return new RouteResult(ordered, Math.Round(totalDistance, 2), Math.Round(totalDuration, 1));
    }

    private static double Haversine(GeoCoordinate origin, GeoCoordinate destination)
    {
        const double earthRadius = 6371.0;
        var dLat = DegreesToRadians(destination.Latitude - origin.Latitude);
        var dLon = DegreesToRadians(destination.Longitude - origin.Longitude);
        var lat1 = DegreesToRadians(origin.Latitude);
        var lat2 = DegreesToRadians(destination.Latitude);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2) * Math.Cos(lat1) * Math.Cos(lat2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadius * c;
    }

    private static double ToDurationMinutes(double distanceKm, double averageSpeedKmh = 45.0) =>
        Math.Round(distanceKm / averageSpeedKmh * 60.0, 1);

    private static double DegreesToRadians(double degrees) => Math.PI * degrees / 180.0;
}
