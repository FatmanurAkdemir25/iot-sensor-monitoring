using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;
using IoTSensor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IoTSensor.Infrastructure.Repositories;

public class AlertRepository(AppDbContext dbContext) : IAlertRepository
{
    public async Task<(IReadOnlyList<Alert> Items, int TotalCount)> GetAlertsAsync(
        Guid? sensorId,
        bool? isAcknowledged,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Alerts
            .AsNoTracking()
            .Include(a => a.Sensor)
            .AsQueryable();

        if (sensorId.HasValue)
        {
            query = query.Where(a => a.SensorId == sensorId.Value);
        }

        if (isAcknowledged.HasValue)
        {
            query = query.Where(a => a.IsAcknowledged == isAcknowledged.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.TriggeredAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Alert?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Alerts
            .Include(a => a.Sensor)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<Alert> alerts, CancellationToken cancellationToken = default)
    {
        var list = alerts.ToList();
        if (list.Count == 0)
        {
            return;
        }

        await dbContext.Alerts.AddRangeAsync(list, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Alert alert, CancellationToken cancellationToken = default)
    {
        dbContext.Alerts.Update(alert);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
