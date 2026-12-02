namespace SolarGuard.Api.Services;

public record InstallationLocation(Guid Id, decimal Latitude, decimal Longitude, decimal RatedPowerKw);

public static class BenchmarkRules
{
    private const double EarthRadiusKm = 6371;

    // haversine razdalja med dvema točkama na Zemlji, v km
    public static double DistanceKm(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
    {
        var dLat = ToRadians((double)(lat2 - lat1));
        var dLon = ToRadians((double)(lon2 - lon1));
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(ToRadians((double)lat1)) * Math.Cos(ToRadians((double)lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusKm * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;

    // izloči sisteme brez nastavljene lokacije, z neveljavno nazivno močjo, ali zunaj razpona moči/razdalje
    public static List<Guid> FindComparable(InstallationLocation target, IEnumerable<InstallationLocation> candidates, double maxDistanceKm = 20, double powerTolerance = 0.2)
    {
        var minPower = target.RatedPowerKw * (1 - (decimal)powerTolerance);
        var maxPower = target.RatedPowerKw * (1 + (decimal)powerTolerance);

        return candidates
            .Where(c => c.Id != target.Id)
            .Where(c => !(c.Latitude == 0 && c.Longitude == 0))
            .Where(c => c.RatedPowerKw > 0)
            .Where(c => c.RatedPowerKw >= minPower && c.RatedPowerKw <= maxPower)
            .Where(c => DistanceKm(target.Latitude, target.Longitude, c.Latitude, c.Longitude) <= maxDistanceKm)
            .Select(c => c.Id)
            .ToList();
    }

    public static (decimal? GroupAvg, int Count, string? Warning) Compare(IReadOnlyList<decimal> groupKwhPerKw, int minGroupSize = 3)
    {
        if (groupKwhPerKw.Count < minGroupSize)
            return (null, groupKwhPerKw.Count, "Premalo primerljivih sistemov za zanesljivo primerjavo.");

        var avg = Math.Round(groupKwhPerKw.Average(), 3);

        return (avg, groupKwhPerKw.Count, null);
    }
}
