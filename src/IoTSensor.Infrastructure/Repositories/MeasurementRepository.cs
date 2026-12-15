using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;
using IoTSensor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IoTSensor.Infrastructure.Repositories;

public class MeasurementRepository(AppDbContext dbContext) : IMeasurementRepository
{
    public async Task<SensorMeasurement?> GetLatestBySensorIdAsync(Guid sensorId, CancellationToken cancellationToken = default)
    {
        return await dbContext.SensorMeasurements
            .AsNoTracking()
            .Where(m => m.SensorId == sensorId)
            .OrderByDescending(m => m.MeasuredAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Dictionary<Guid, SensorMeasurement>> GetLatestForSensorsAsync(
        IEnumerable<Guid> sensorIds,
        CancellationToken cancellationToken = default)
    {
        var idList = sensorIds.Distinct().ToList();
        if (idList.Count == 0)
        {
            return new Dictionary<Guid, SensorMeasurement>();
        }

        var latestList = await dbContext.SensorMeasurements
            .AsNoTracking()
            .Where(m => idList.Contains(m.SensorId))
            .GroupBy(m => m.SensorId)
            .Select(g => g.OrderByDescending(m => m.MeasuredAt).First())
            .ToListAsync(cancellationToken);

        return latestList.ToDictionary(m => m.SensorId);
    }

    public async Task<(IReadOnlyList<SensorMeasurement> Items, int TotalCount)> GetHistoryAsync(
        Guid sensorId,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.SensorMeasurements
            .AsNoTracking()
            .Where(m => m.SensorId == sensorId);

        if (from.HasValue)
        {
            var fromUtc = DateTime.SpecifyKind(from.Value, DateTimeKind.Utc);
            query = query.Where(m => m.MeasuredAt >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = DateTime.SpecifyKind(to.Value, DateTimeKind.Utc);
            query = query.Where(m => m.MeasuredAt <= toUtc);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(m => m.MeasuredAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<SensorMeasurement>> GetByRangeAsync(
        Guid sensorId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = DateTime.SpecifyKind(from, DateTimeKind.Utc);
        var toUtc = DateTime.SpecifyKind(to, DateTimeKind.Utc);

        return await dbContext.SensorMeasurements
            .AsNoTracking()
            .Where(m => m.SensorId == sensorId && m.MeasuredAt >= fromUtc && m.MeasuredAt <= toUtc)
            .OrderBy(m => m.MeasuredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(SensorMeasurement measurement, CancellationToken cancellationToken = default)
    {
        await dbContext.SensorMeasurements.AddAsync(measurement, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<SensorMeasurement> measurements, CancellationToken cancellationToken = default)
    {
        await dbContext.SensorMeasurements.AddRangeAsync(measurements, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
