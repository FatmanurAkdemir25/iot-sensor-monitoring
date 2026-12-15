using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;
using IoTSensor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IoTSensor.Infrastructure.Repositories;

public class SensorRepository(AppDbContext dbContext) : ISensorRepository
{
    public async Task<IReadOnlyList<Sensor>> GetAllAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Sensors.AsNoTracking();

        if (isActive.HasValue)
        {
            query = query.Where(s => s.IsActive == isActive.Value);
        }

        return await query
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Sensor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Sensors
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Sensors
            .AsNoTracking()
            .AnyAsync(s => s.Id == id, cancellationToken);
    }

    public async Task AddAsync(Sensor sensor, CancellationToken cancellationToken = default)
    {
        await dbContext.Sensors.AddAsync(sensor, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Sensor sensor, CancellationToken cancellationToken = default)
    {
        dbContext.Sensors.Update(sensor);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Sensor sensor, CancellationToken cancellationToken = default)
    {
        dbContext.Sensors.Remove(sensor);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
