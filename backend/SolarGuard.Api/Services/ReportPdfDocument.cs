using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SolarGuard.Api.Services;

// risanje poročila (formatiranje, ne poslovna logika) - podatki so že izračunani v ReportRules/ReportService
public class ReportPdfDocument(
    string installationName,
    DateTime from,
    DateTime to,
    decimal totalKwh,
    decimal totalEuros,
    IReadOnlyList<(DateOnly Day, decimal Kwh, decimal AvgTemperature)> daily) : IDocument
{
    private const float ChartHeight = 120f;
    private const float BarSpacing = 12f;

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public DocumentSettings GetSettings() => DocumentSettings.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(2, Unit.Centimetre);
            page.Header().Text($"Poročilo o proizvodnji: {installationName}").FontSize(18).SemiBold();
            page.Content().Column(column =>
            {
                column.Spacing(10);
                column.Item().Text($"Obdobje: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}");

                if (daily.Count == 0)
                {
                    column.Item().PaddingTop(20).Text("Za izbrano obdobje ni podatkov o proizvodnji.").FontColor(Colors.Red.Medium);

                    return;
                }

                column.Item().Text($"Skupna proizvodnja: {totalKwh:0.##} kWh");
                column.Item().Text($"Izračunan prihranek: {totalEuros:0.##} €");
                column.Item().Row(legend =>
                {
                    legend.AutoItem().Height(10).Width(10).Background(Colors.Blue.Medium);
                    legend.AutoItem().PaddingLeft(4).PaddingRight(12).Text("proizvodnja (kWh)").FontSize(8);
                    legend.AutoItem().Text("°C").FontSize(8).FontColor(Colors.Orange.Darken2).SemiBold();
                    legend.AutoItem().PaddingLeft(4).Text("povprečna dnevna temperatura").FontSize(8);
                });
                column.Item().PaddingTop(10).Element(c => DrawChart(c, daily));
            });
        });
    }

    private static void DrawChart(IContainer container, IReadOnlyList<(DateOnly Day, decimal Kwh, decimal AvgTemperature)> daily)
    {
        var max = daily.Max(d => d.Kwh);
        if (max <= 0)
            max = 1;

        container.Height(ChartHeight + 55).Row(row =>
        {
            row.Spacing(BarSpacing);
            foreach (var (day, kwh, avgTemp) in daily)
            {
                var barHeight = Math.Clamp((float)(kwh / max) * ChartHeight, 2f, ChartHeight);
                row.RelativeItem().Column(bar =>
                {
                    bar.Item().AlignCenter().Text($"{avgTemp:0.#} °C").FontSize(7).FontColor(Colors.Orange.Darken2).SemiBold();
                    bar.Item().Height(ChartHeight - barHeight);
                    bar.Item().Height(barHeight).PaddingHorizontal(4).Background(Colors.Blue.Medium);
                    bar.Item().PaddingTop(3).AlignCenter().Text(day.ToString("dd.MM")).FontSize(7).SemiBold();
                    bar.Item().AlignCenter().Text($"{kwh:0.#} kWh").FontSize(6).FontColor(Colors.Grey.Darken1);
                });
            }
        });
    }
}
