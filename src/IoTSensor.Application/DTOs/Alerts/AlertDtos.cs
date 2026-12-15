namespace IoTSensor.Application.DTOs.Alerts;

public sealed record AlertResponseDto(
    Guid Id,
    Guid SensorId,
    string SensorName,
    Guid MeasurementId,
    string Metric,
    double Value,
    double Threshold,
    string Severity,
    string Message,
    DateTime TriggeredAt,
    bool IsAcknowledged);
