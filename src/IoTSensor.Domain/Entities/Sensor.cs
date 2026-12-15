namespace IoTSensor.Domain.Entities;

public class Sensor
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<SensorMeasurement> Measurements { get; set; } = new List<SensorMeasurement>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
}
