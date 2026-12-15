using IoTSensor.Application.DTOs.Alerts;
using IoTSensor.Application.DTOs.Common;
using IoTSensor.Application.DTOs.Measurements;
using IoTSensor.Application.DTOs.Sensors;
using IoTSensor.Domain.Entities;

namespace IoTSensor.Application.Interfaces;

public interface ISensorService
{
    Task<IReadOnlyList<SensorResponseDto>> GetAllAsync(bool? isActive = null, CancellationToken cancellationToken = default);
    Task<SensorResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SensorResponseDto> CreateAsync(CreateSensorRequestDto request, CancellationToken cancellationToken = default);
    Task<SensorResponseDto> UpdateAsync(Guid id, UpdateSensorRequestDto request, CancellationToken cancellationToken = default);
    Task<SensorResponseDto> SetStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IMeasurementService
{
    Task<MeasurementResponseDto> AddManualAsync(Guid sensorId, CreateMeasurementRequestDto request, CancellationToken cancellationToken = default);
    Task<MeasurementResponseDto> GetLatestAsync(Guid sensorId, CancellationToken cancellationToken = default);
    Task<PagedResultDto<MeasurementResponseDto>> GetHistoryAsync(
        Guid sensorId,
        DateTime? from,
        DateTime? to,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
    Task<SensorStatisticsResponseDto> GetStatisticsAsync(
        Guid sensorId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);
    Task<int> SimulateActiveSensorsAsync(CancellationToken cancellationToken = default);
}

public interface IAlertService
{
    Task<PagedResultDto<AlertResponseDto>> GetAlertsAsync(
        Guid? sensorId = null,
        bool? isAcknowledged = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
    Task<AlertResponseDto> AcknowledgeAsync(Guid alertId, CancellationToken cancellationToken = default);
}

public interface IMeasurementGenerator
{
    SensorMeasurement GenerateNext(Sensor sensor, SensorMeasurement? previousMeasurement, DateTime? timestampUtc = null);
}

public interface IAlertEvaluator
{
    IReadOnlyList<Alert> Evaluate(Sensor sensor, SensorMeasurement measurement);
}

public interface IStatisticsCalculator
{
    SensorStatisticsResponseDto Calculate(
        Sensor sensor,
        DateTime from,
        DateTime to,
        IReadOnlyCollection<SensorMeasurement> measurements);
}
