namespace SolarGuard.Api.Models;

public record BenchmarkResult(string Period, decimal OwnKwhPerKw, decimal? GroupAvgKwhPerKw, int ComparableCount, string? Warning);
