using Microsoft.EntityFrameworkCore;
using SolarGuard.Api.Data;
using SolarGuard.Api.Models;

namespace SolarGuard.Api.Services;

public class BenchmarkService(AppDbContext db)
{
    public async Task<BenchmarkResult> Get(Installation installation, string period, DateTime now)
    {
        if (installation.Latitude == 0 && installation.Longitude == 0)
            return new BenchmarkResult(period, 0, null, 0, "Lokacija sistema ni nastavljena, primerjave ni mogoče izračunati.");

        var (from, to) = ProductionService.Window(period, now);
        var candidates = await db.Installations
            .Where(i => i.Id != installation.Id)
            .Select(i => new InstallationLocation(i.Id, i.Latitude, i.Longitude, i.RatedPowerKw))
            .AsNoTracking()
            .ToListAsync();
        var target = new InstallationLocation(installation.Id, installation.Latitude, installation.Longitude, installation.RatedPowerKw);
        var comparableIds = BenchmarkRules.FindComparable(target, candidates);

        var groupKwhPerKw = new List<decimal>();
        foreach (var id in comparableIds)
        {
            var kwh = await KwhInWindow(id, from, to);
            var power = candidates.First(c => c.Id == id).RatedPowerKw;
            groupKwhPerKw.Add(kwh / power);
        }

        var ownKwh = await KwhInWindow(installation.Id, from, to);
        var ownKwhPerKw = installation.RatedPowerKw > 0 ? ownKwh / installation.RatedPowerKw : 0;
        var (avg, count, warning) = BenchmarkRules.Compare(groupKwhPerKw);

        return new BenchmarkResult(period, ownKwhPerKw, avg, count, warning);
    }

    private async Task<decimal> KwhInWindow(Guid installationId, DateTime from, DateTime to)
    {
        var panelIds = db.Devices.Where(d => d.InstallationId == installationId && d.Type == DeviceType.Panel).Select(d => d.Id);

        return await db.Measurements
            .Where(m => panelIds.Contains(m.DeviceId) && m.Timestamp >= from && m.Timestamp < to)
            .SumAsync(m => (decimal?)m.ProductionKwh) ?? 0;
    }
}
