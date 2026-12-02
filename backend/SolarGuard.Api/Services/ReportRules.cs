using System.Globalization;
using System.Text;
using SolarGuard.Api.Models;

namespace SolarGuard.Api.Services;

public record MeasurementRow(string DeviceSerial, DateTime Timestamp, decimal ProductionKwh, decimal Temperature);

public static class ReportRules
{
    private const string CsvHeader = "Čas;Naprava;Proizvodnja (kWh);Temperatura (°C)";

    public static string BuildCsv(IReadOnlyList<MeasurementRow> rows)
    {
        var sb = new StringBuilder();
        sb.Append(CsvHeader).Append('\n');
        foreach (var row in rows)
            sb.Append(row.Timestamp.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture))
                .Append(';').Append(row.DeviceSerial)
                .Append(';').Append(FormatDecimal(row.ProductionKwh))
                .Append(';').Append(FormatDecimal(row.Temperature))
                .Append('\n');

        return sb.ToString();
    }

    private static string FormatDecimal(decimal value) =>
        value.ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',');

    // ure urejene po datumu naraščajoče, dan pripada lokalnemu datumu ure (ure prihajajo že v UTC, a sistemi so v Sloveniji - za dnevni graf zadošča groba razporeditev po koledarskem dnevu)
    public static List<(DateOnly Day, decimal Kwh)> DailyTotals(IEnumerable<HourlyProduction> hours) =>
        hours
            .GroupBy(h => DateOnly.FromDateTime(h.Hour))
            .Select(g => (Day: g.Key, Kwh: g.Sum(h => h.Kwh)))
            .OrderBy(d => d.Day)
            .ToList();

    public static List<HourlyProduction> HourlyTotals(IEnumerable<MeasurementRow> rows) =>
        rows
            .GroupBy(r => r.Timestamp)
            .Select(g => new HourlyProduction(g.Key, g.Sum(r => r.ProductionKwh)))
            .OrderBy(h => h.Hour)
            .ToList();

    public static List<(DateOnly Day, decimal AvgTemperature)> DailyAvgTemperatures(IEnumerable<MeasurementRow> rows) =>
        rows
            .GroupBy(r => DateOnly.FromDateTime(r.Timestamp))
            .Select(g => (Day: g.Key, AvgTemperature: Round(g.Average(r => r.Temperature))))
            .OrderBy(d => d.Day)
            .ToList();

    // združi dnevno proizvodnjo in povprečno temperaturo za graf; dan brez temperaturnih meritev dobi 0
    public static List<(DateOnly Day, decimal Kwh, decimal AvgTemperature)> DailyChart(
        IReadOnlyList<(DateOnly Day, decimal Kwh)> dailyKwh, IReadOnlyList<(DateOnly Day, decimal AvgTemperature)> dailyTemp)
    {
        var temps = dailyTemp.ToDictionary(d => d.Day, d => d.AvgTemperature);

        return dailyKwh.Select(d => (d.Day, d.Kwh, temps.GetValueOrDefault(d.Day))).ToList();
    }

    public static (decimal Kwh, decimal Euros) TotalForPeriod(IEnumerable<HourlyProduction> hours, IReadOnlyList<ElectricityPriceChange> prices)
    {
        decimal kwh = 0, euros = 0;
        foreach (var hour in hours)
        {
            kwh += hour.Kwh;
            if (prices.Count > 0)
                euros += hour.Kwh * SavingsRules.PriceAt(prices, hour.Hour);
        }

        return (Round(kwh), Round(euros));
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static readonly (string From, char To)[] Diacritics =
    [
        ("čć", 'c'), ("šś", 's'), ("žź", 'z'), ("đ", 'd'),
    ];

    // ime datoteke: male črke, presledki/posebni znaki -> "-", brez šumnikov (varno za Content-Disposition in vse operacijske sisteme)
    public static string Slug(string name)
    {
        var sb = new StringBuilder();
        var lastWasDash = true; // brez vodilnega "-"
        foreach (var c in name.Trim().ToLowerInvariant())
        {
            var mapped = MapDiacritic(c);
            if (char.IsLetterOrDigit(mapped) && mapped < 128)
            {
                sb.Append(mapped);
                lastWasDash = false;
            }
            else if (!lastWasDash)
            {
                sb.Append('-');
                lastWasDash = true;
            }
        }

        return sb.ToString().TrimEnd('-');
    }

    private static char MapDiacritic(char c)
    {
        foreach (var (from, to) in Diacritics)
            if (from.Contains(c))
                return to;

        return c;
    }
}
