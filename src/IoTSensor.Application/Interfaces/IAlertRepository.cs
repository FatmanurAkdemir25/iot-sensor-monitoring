using IoTSensor.Domain.Entities;

namespace IoTSensor.Application.Interfaces;

public interface IAlertRepository
{
    Task<(IReadOnlyList<Alert> Items, int TotalCount)> GetAlertsAsync(
        Guid? sensorId,
        bool? isAcknowledged,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<Alert?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<Alert> alerts, CancellationToken cancellationToken = default);
    Task UpdateAsync(Alert alert, CancellationToken cancellationToken = default);
}
