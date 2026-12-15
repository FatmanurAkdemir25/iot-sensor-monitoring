using IoTSensor.Domain.Enums;

namespace IoTSensor.Domain.Entities;

public class Alert
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SensorId { get; set; }
    public Guid MeasurementId { get; set; }
    public string Metric { get; set; } = string.Empty;
    public double Value { get; set; }
    public double Threshold { get; set; }
    public AlertSeverity Severity { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
    public bool IsAcknowledged { get; set; }

    public Sensor Sensor { get; set; } = null!;
    public SensorMeasurement Measurement { get; set; } = null!;
}
