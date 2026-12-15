using IoTSensor.Domain.Entities;

namespace IoTSensor.Application.Interfaces;

public interface ISensorRepository
{
    Task<IReadOnlyList<Sensor>> GetAllAsync(bool? isActive = null, CancellationToken cancellationToken = default);
    Task<Sensor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Sensor sensor, CancellationToken cancellationToken = default);
    Task UpdateAsync(Sensor sensor, CancellationToken cancellationToken = default);
    Task DeleteAsync(Sensor sensor, CancellationToken cancellationToken = default);
}
