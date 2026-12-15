using IoTSensor.Application.Services;
using IoTSensor.Domain.Entities;

namespace IoTSensor.UnitTests;

public sealed class StatisticsCalculatorTests
{
    private readonly StatisticsCalculator _calculator = new();

    private static Sensor CreateSensor() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Server Room Alpha",
        Type = "Environmental",
        Location = "Rack A1"
    };

    [Fact]
    public void Calculate_WithMultipleMeasurements_ComputesAccurateMinMaxAverageAndCount()
    {
        var sensor = CreateSensor();
        var from = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);
        var to = new DateTime(2026, 12, 15, 11, 0, 0, DateTimeKind.Utc);
        var measurements = new List<SensorMeasurement>
        {
            new() { SensorId = sensor.Id, Temperature = 20.0, Humidity = 40.0, Pressure = 1000.0, MeasuredAt = from.AddMinutes(5) },
            new() { SensorId = sensor.Id, Temperature = 25.0, Humidity = 50.0, Pressure = 1010.0, MeasuredAt = from.AddMinutes(15) },
            new() { SensorId = sensor.Id, Temperature = 30.0, Humidity = 60.0, Pressure = 1020.0, MeasuredAt = from.AddMinutes(30) }
        };

        var stats = _calculator.Calculate(sensor, from, to, measurements);

        Assert.Equal(sensor.Id, stats.SensorId);
        Assert.Equal(sensor.Name, stats.SensorName);
        Assert.Equal(3, stats.TotalMeasurements);

        Assert.Equal(20.0, stats.Temperature.Min);
        Assert.Equal(30.0, stats.Temperature.Max);
        Assert.Equal(25.0, stats.Temperature.Average);

        Assert.Equal(40.0, stats.Humidity.Min);
        Assert.Equal(60.0, stats.Humidity.Max);
        Assert.Equal(50.0, stats.Humidity.Average);

        Assert.Equal(1000.0, stats.Pressure.Min);
        Assert.Equal(1020.0, stats.Pressure.Max);
        Assert.Equal(1010.0, stats.Pressure.Average);
    }

    [Fact]
    public void Calculate_WithEmptyMeasurements_ReturnsZeroCountAndNullSummaries()
    {
        var sensor = CreateSensor();
        var from = DateTime.UtcNow.AddHours(-1);
        var to = DateTime.UtcNow;

        var stats = _calculator.Calculate(sensor, from, to, Array.Empty<SensorMeasurement>());

        Assert.Equal(0, stats.TotalMeasurements);
        Assert.Null(stats.Temperature.Min);
        Assert.Null(stats.Temperature.Max);
        Assert.Null(stats.Temperature.Average);
        Assert.Null(stats.Humidity.Average);
        Assert.Null(stats.Pressure.Average);
    }

    [Fact]
    public void Calculate_WithSingleMeasurement_ReturnsIdenticalMinMaxAverage()
    {
        var sensor = CreateSensor();
        var from = DateTime.UtcNow.AddHours(-1);
        var to = DateTime.UtcNow;
        var measurements = new List<SensorMeasurement>
        {
            new() { SensorId = sensor.Id, Temperature = 22.35, Humidity = 48.75, Pressure = 1013.25, MeasuredAt = from.AddMinutes(10) }
        };

        var stats = _calculator.Calculate(sensor, from, to, measurements);

        Assert.Equal(1, stats.TotalMeasurements);
        Assert.Equal(22.35, stats.Temperature.Min);
        Assert.Equal(22.35, stats.Temperature.Max);
        Assert.Equal(22.35, stats.Temperature.Average);
    }
}
