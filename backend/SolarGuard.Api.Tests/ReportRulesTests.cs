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

    [Fact]
    public void HourlyTotals_SumsAcrossDevicesPerHour()
    {
        var rows = new List<MeasurementRow>
        {
            new("SN-1", new DateTime(2026, 6, 15, 10, 0, 0), 2m, 20m),
            new("SN-2", new DateTime(2026, 6, 15, 10, 0, 0), 1m, 22m),
            new("SN-1", new DateTime(2026, 6, 15, 11, 0, 0), 3m, 21m),
        };

        var hours = ReportRules.HourlyTotals(rows);

        Assert.Equal(2, hours.Count);
        Assert.Equal(new DateTime(2026, 6, 15, 10, 0, 0), hours[0].Hour);
        Assert.Equal(3m, hours[0].Kwh);
        Assert.Equal(3m, hours[1].Kwh);
    }

    [Fact]
    public void DailyAvgTemperatures_AveragesAcrossRowsPerDay()
    {
        var rows = new List<MeasurementRow>
        {
            new("SN-1", new DateTime(2026, 6, 15, 10, 0, 0), 2m, 20m),
            new("SN-2", new DateTime(2026, 6, 15, 10, 0, 0), 1m, 24m),
            new("SN-1", new DateTime(2026, 6, 16, 10, 0, 0), 3m, 10m),
        };

        var temps = ReportRules.DailyAvgTemperatures(rows);

        Assert.Equal(new DateOnly(2026, 6, 15), temps[0].Day);
        Assert.Equal(22m, temps[0].AvgTemperature);
        Assert.Equal(new DateOnly(2026, 6, 16), temps[1].Day);
        Assert.Equal(10m, temps[1].AvgTemperature);
    }

    [Fact]
    public void DailyChart_CombinesKwhAndTemperatureByDay()
    {
        var dailyKwh = new List<(DateOnly Day, decimal Kwh)> { (new DateOnly(2026, 6, 15), 5m), (new DateOnly(2026, 6, 16), 3m) };
        var dailyTemp = new List<(DateOnly Day, decimal AvgTemperature)> { (new DateOnly(2026, 6, 15), 21m) };

        var chart = ReportRules.DailyChart(dailyKwh, dailyTemp);

        Assert.Equal(2, chart.Count);
        Assert.Equal(21m, chart[0].AvgTemperature);
        Assert.Equal(0m, chart[1].AvgTemperature); // dan brez temperaturnih meritev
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
