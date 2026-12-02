using SolarGuard.Api.Models;
using SolarGuard.Api.Services;
using Xunit;

namespace SolarGuard.Api.Tests;

public class ReportRulesTests
{
    [Fact]
    public void BuildCsv_NoRows_ReturnsHeaderOnly()
    {
        var csv = ReportRules.BuildCsv([]);

        Assert.Equal("Čas;Naprava;Proizvodnja (kWh);Temperatura (°C)\n", csv);
    }

    [Fact]
    public void BuildCsv_FormatsDecimalWithCommaAndSemicolonDelimiter()
    {
        var rows = new List<MeasurementRow>
        {
            new("SN-1", new DateTime(2026, 6, 15, 10, 0, 0), 1.5m, 22.75m),
        };

        var csv = ReportRules.BuildCsv(rows);

        Assert.Equal("Čas;Naprava;Proizvodnja (kWh);Temperatura (°C)\n2026-06-15 10:00;SN-1;1,5;22,75\n", csv);
    }

    [Fact]
    public void DailyTotals_SumsHoursPerDay()
    {
        var hours = new List<HourlyProduction>
        {
            new(new DateTime(2026, 6, 15, 10, 0, 0), 2m),
            new(new DateTime(2026, 6, 15, 14, 0, 0), 1m),
            new(new DateTime(2026, 6, 16, 10, 0, 0), 3m),
        };

        var totals = ReportRules.DailyTotals(hours);

        Assert.Equal(2, totals.Count);
        Assert.Equal(new DateOnly(2026, 6, 15), totals[0].Day);
        Assert.Equal(3m, totals[0].Kwh);
        Assert.Equal(new DateOnly(2026, 6, 16), totals[1].Day);
        Assert.Equal(3m, totals[1].Kwh);
    }

    [Fact]
    public void DailyTotals_NoHours_ReturnsEmptyList()
    {
        var totals = ReportRules.DailyTotals([]);

        Assert.Empty(totals);
    }

    [Fact]
    public void TotalForPeriod_SumsProductionAndSavings()
    {
        var hours = new List<HourlyProduction>
        {
            new(new DateTime(2026, 6, 15, 10, 0, 0), 2m),
            new(new DateTime(2026, 6, 15, 14, 0, 0), 1m),
        };
        var prices = new List<ElectricityPriceChange> { new() { ValidFrom = new DateTime(2000, 1, 1), PricePerKwh = 0.5m } };

        var (kwh, euros) = ReportRules.TotalForPeriod(hours, prices);

        Assert.Equal(3m, kwh);
        Assert.Equal(1.5m, euros);
    }

    [Fact]
    public void TotalForPeriod_NoPrices_ReturnsZeroEuros()
    {
        var hours = new List<HourlyProduction> { new(new DateTime(2026, 6, 15, 10, 0, 0), 2m) };

        var (kwh, euros) = ReportRules.TotalForPeriod(hours, []);

        Assert.Equal(2m, kwh);
        Assert.Equal(0m, euros);
    }

    [Theory]
    [InlineData("Hiša 1", "hisa-1")]
    [InlineData("  Sistem   Žan  ", "sistem-zan")]
    [InlineData("Čebelica/Čar!!", "cebelica-car")]
    public void Slug_ReplacesSpacesAndSpecialCharacters(string name, string expected)
    {
        Assert.Equal(expected, ReportRules.Slug(name));
    }
}
