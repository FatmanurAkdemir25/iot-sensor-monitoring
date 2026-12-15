namespace IoTSensor.Application.DTOs.Measurements;

public sealed record MeasurementResponseDto(
    Guid Id,
    Guid SensorId,
    double Temperature,
    double Humidity,
    double Pressure,
    DateTime MeasuredAt);

public sealed record CreateMeasurementRequestDto(
    double Temperature,
    double Humidity,
    double Pressure,
    DateTime? MeasuredAt = null);

public sealed record MetricSummaryDto(
    double? Min,
    double? Max,
    double? Average);

public sealed record SensorStatisticsResponseDto(
    Guid SensorId,
    string SensorName,
    DateTime From,
    DateTime To,
    int TotalMeasurements,
    MetricSummaryDto Temperature,
    MetricSummaryDto Humidity,
    MetricSummaryDto Pressure);
