using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using SolarGuard.Api.Data;
using SolarGuard.Api.Models;

namespace SolarGuard.Api.Services;

public class ReportService(AppDbContext db)
{
    public async Task<List<MeasurementRow>> GetMeasurementRows(Installation installation, DateTime from, DateTime to)
    {
        var devices = db.Devices.Where(d => d.InstallationId == installation.Id);

        return await db.Measurements
            .Where(m => devices.Any(d => d.Id == m.DeviceId) && m.Timestamp >= from && m.Timestamp <= to)
            .Join(devices, m => m.DeviceId, d => d.Id, (m, d) => new { m, d })
            .OrderBy(x => x.m.Timestamp).ThenBy(x => x.d.SerialNumber)
            .Select(x => new MeasurementRow(x.d.SerialNumber, x.m.Timestamp, x.m.ProductionKwh, x.m.Temperature))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<string> GetCsv(Installation installation, DateTime from, DateTime to)
    {
        var rows = await GetMeasurementRows(installation, from, to);

        return ReportRules.BuildCsv(rows);
    }

    public async Task<byte[]> GetPdf(Installation installation, DateTime from, DateTime to)
    {
        var devices = db.Devices.Where(d => d.InstallationId == installation.Id);
        var hours = await db.Measurements
            .Where(m => devices.Any(d => d.Id == m.DeviceId) && m.Timestamp >= from && m.Timestamp <= to)
            .GroupBy(m => m.Timestamp)
            .Select(g => new HourlyProduction(g.Key, g.Sum(m => m.ProductionKwh)))
            .AsNoTracking()
            .ToListAsync();
        var prices = await db.ElectricityPriceChanges
            .Where(c => c.InstallationId == installation.Id)
            .OrderBy(c => c.ValidFrom)
            .AsNoTracking()
            .ToListAsync();

        var daily = ReportRules.DailyTotals(hours);
        var (kwh, euros) = ReportRules.TotalForPeriod(hours, prices);
        var document = new ReportPdfDocument(installation.Name, from, to, kwh, euros, daily);

        return document.GeneratePdf();
    }
}
