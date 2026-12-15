using IoTSensor.Domain.Entities;

namespace IoTSensor.Application.Interfaces;

public interface IMeasurementRepository
{
    Task<SensorMeasurement?> GetLatestBySensorIdAsync(Guid sensorId, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, SensorMeasurement>> GetLatestForSensorsAsync(IEnumerable<Guid> sensorIds, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<SensorMeasurement> Items, int TotalCount)> GetHistoryAsync(
        Guid sensorId,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SensorMeasurement>> GetByRangeAsync(
        Guid sensorId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);
    Task AddAsync(SensorMeasurement measurement, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<SensorMeasurement> measurements, CancellationToken cancellationToken = default);
}
