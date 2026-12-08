using SolarGuard.Api.Services;
using Xunit;

namespace SolarGuard.Api.Tests;

public class BenchmarkRulesTests
{
    [Fact]
    public void DistanceKm_LjubljanaToMaribor_ReturnsApproximately95Km()
    {
        var distance = BenchmarkRules.DistanceKm(46.0569m, 14.5058m, 46.5547m, 15.6459m);

        Assert.InRange(distance, 85, 105);
    }

    [Fact]
    public void DistanceKm_SamePoint_ReturnsZero()
    {
        var distance = BenchmarkRules.DistanceKm(46m, 14m, 46m, 14m);

        Assert.Equal(0, distance, 3);
    }

    private static InstallationLocation Loc(decimal lat, decimal lon, decimal power) =>
        new(Guid.NewGuid(), lat, lon, power);

    [Fact]
    public void FindComparable_ExcludesTooFarOrDifferentPower()
    {
        var target = Loc(46.0569m, 14.5058m, 10m);
        var nearSimilar = Loc(46.0600m, 14.5100m, 11m); // blizu, +10% moči
        var nearTooWeak = Loc(46.0600m, 14.5100m, 5m); // blizu, a -50% moči
        var farSimilar = Loc(46.5547m, 15.6459m, 10m); // ~95 km stran

        var result = BenchmarkRules.FindComparable(target, [nearSimilar, nearTooWeak, farSimilar]);

        Assert.Equal([nearSimilar.Id], result);
    }

    [Fact]
    public void FindComparable_ExcludesSystemsWithoutLocationOrInvalidPower()
    {
        var target = Loc(46.0569m, 14.5058m, 10m);
        var noLocation = Loc(0m, 0m, 10m);
        var noPower = Loc(46.0600m, 14.5100m, 0m);

        var result = BenchmarkRules.FindComparable(target, [noLocation, noPower]);

        Assert.Empty(result);
    }

    [Fact]
    public void FindComparable_ExcludesTargetItself()
    {
        var target = Loc(46.0569m, 14.5058m, 10m);
        var self = new InstallationLocation(target.Id, target.Latitude, target.Longitude, target.RatedPowerKw);

        var result = BenchmarkRules.FindComparable(target, [self]);

        Assert.Empty(result);
    }

    [Fact]
    public void Compare_FewerThanMinGroupSize_ReturnsWarningAndNullAverage()
    {
        var (avg, count, warning) = BenchmarkRules.Compare([1m, 2m]);

        Assert.Null(avg);
        Assert.Equal(2, count);
        Assert.NotNull(warning);
    }

    [Fact]
    public void Compare_EnoughSystems_ReturnsAverage()
    {
        var (avg, count, warning) = BenchmarkRules.Compare([1m, 2m, 3m]);

        Assert.Equal(2m, avg);
        Assert.Equal(3, count);
        Assert.Null(warning);
    }
}
