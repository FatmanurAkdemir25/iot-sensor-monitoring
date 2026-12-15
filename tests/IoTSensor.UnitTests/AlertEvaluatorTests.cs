using IoTSensor.Application.Options;
using IoTSensor.Application.Services;
using IoTSensor.Domain.Entities;
using IoTSensor.Domain.Enums;

namespace IoTSensor.UnitTests;

public sealed class AlertEvaluatorTests
{
    private readonly AlertEvaluator _evaluator = new(
        Microsoft.Extensions.Options.Options.Create(new AlertThresholdOptions
        {
            TemperatureWarningMax = 35.0,
            TemperatureCriticalMax = 40.0,
            TemperatureWarningMin = 5.0,
            HumidityWarningMax = 80.0,
            HumidityCriticalMax = 90.0,
            HumidityWarningMin = 20.0,
            PressureWarningMax = 1035.0,
            PressureWarningMin = 980.0
        }));

    private static Sensor CreateSensor() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Boiler Room Sensor",
        Type = "Industrial",
        Location = "Basement"
    };

    [Fact]
    public void Evaluate_WithinNormalThresholds_ReturnsNoAlerts()
    {
        var sensor = CreateSensor();
        var measurement = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = 24.5,
            Humidity = 50.0,
            Pressure = 1013.2
        };

        var alerts = _evaluator.Evaluate(sensor, measurement);

        Assert.Empty(alerts);
    }

    [Fact]
    public void Evaluate_TemperatureAboveCriticalThreshold_ReturnsSingleCriticalAlert()
    {
        var sensor = CreateSensor();
        var measurement = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = 42.5,
            Humidity = 50.0,
            Pressure = 1013.0
        };

        var alerts = _evaluator.Evaluate(sensor, measurement);

        var alert = Assert.Single(alerts);
        Assert.Equal("Temperature", alert.Metric);
        Assert.Equal(AlertSeverity.Critical, alert.Severity);
        Assert.Equal(40.0, alert.Threshold);
        Assert.Equal(42.5, alert.Value);
    }

    [Fact]
    public void Evaluate_TemperatureInWarningBand_ReturnsWarningAlert()
    {
        var sensor = CreateSensor();
        var measurement = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = 37.2,
            Humidity = 50.0,
            Pressure = 1013.0
        };

        var alerts = _evaluator.Evaluate(sensor, measurement);

        var alert = Assert.Single(alerts);
        Assert.Equal("Temperature", alert.Metric);
        Assert.Equal(AlertSeverity.Warning, alert.Severity);
        Assert.Equal(35.0, alert.Threshold);
    }

    [Fact]
    public void Evaluate_MultipleMetricsOutOfBounds_ReturnsAlertForEachBreachedMetric()
    {
        var sensor = CreateSensor();
        var measurement = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = 2.0,    // below 5.0 -> Warning
            Humidity = 93.5,      // above 90.0 -> Critical
            Pressure = 970.0      // below 980.0 -> Warning
        };

        var alerts = _evaluator.Evaluate(sensor, measurement);

        Assert.Equal(3, alerts.Count);
        Assert.Contains(alerts, a => a.Metric == "Temperature" && a.Severity == AlertSeverity.Warning);
        Assert.Contains(alerts, a => a.Metric == "Humidity" && a.Severity == AlertSeverity.Critical);
        Assert.Contains(alerts, a => a.Metric == "Pressure" && a.Severity == AlertSeverity.Warning);
    }
}
