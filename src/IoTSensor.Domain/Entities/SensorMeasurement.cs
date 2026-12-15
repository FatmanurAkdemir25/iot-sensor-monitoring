namespace IoTSensor.Domain.Entities;

public class SensorMeasurement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SensorId { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public double Pressure { get; set; }
    public DateTime MeasuredAt { get; set; } = DateTime.UtcNow;

    public Sensor Sensor { get; set; } = null!;
}
