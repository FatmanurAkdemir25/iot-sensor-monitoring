using IoTSensor.Application.Interfaces;
using IoTSensor.Application.Options;
using IoTSensor.Domain.Entities;
using IoTSensor.Domain.Enums;
using Microsoft.Extensions.Options;

namespace IoTSensor.Application.Services;

public sealed class AlertEvaluator(IOptions<AlertThresholdOptions> options) : IAlertEvaluator
{
    private readonly AlertThresholdOptions _thresholds = options.Value;

    public IReadOnlyList<Alert> Evaluate(Sensor sensor, SensorMeasurement measurement)
    {
        var alerts = new List<Alert>();

        // Temperature checks
        if (measurement.Temperature > _thresholds.TemperatureCriticalMax)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Temperature",
                measurement.Temperature,
                _thresholds.TemperatureCriticalMax,
                AlertSeverity.Critical,
                $"Critical high temperature on sensor '{sensor.Name}': {measurement.Temperature:F2}°C exceeds {_thresholds.TemperatureCriticalMax:F2}°C."));
        }
        else if (measurement.Temperature > _thresholds.TemperatureWarningMax)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Temperature",
                measurement.Temperature,
                _thresholds.TemperatureWarningMax,
                AlertSeverity.Warning,
                $"High temperature warning on sensor '{sensor.Name}': {measurement.Temperature:F2}°C exceeds {_thresholds.TemperatureWarningMax:F2}°C."));
        }
        else if (measurement.Temperature < _thresholds.TemperatureWarningMin)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Temperature",
                measurement.Temperature,
                _thresholds.TemperatureWarningMin,
                AlertSeverity.Warning,
                $"Low temperature warning on sensor '{sensor.Name}': {measurement.Temperature:F2}°C is below {_thresholds.TemperatureWarningMin:F2}°C."));
        }

        // Humidity checks
        if (measurement.Humidity > _thresholds.HumidityCriticalMax)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Humidity",
                measurement.Humidity,
                _thresholds.HumidityCriticalMax,
                AlertSeverity.Critical,
                $"Critical high humidity on sensor '{sensor.Name}': {measurement.Humidity:F2}% exceeds {_thresholds.HumidityCriticalMax:F2}%."));
        }
        else if (measurement.Humidity > _thresholds.HumidityWarningMax)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Humidity",
                measurement.Humidity,
                _thresholds.HumidityWarningMax,
                AlertSeverity.Warning,
                $"High humidity warning on sensor '{sensor.Name}': {measurement.Humidity:F2}% exceeds {_thresholds.HumidityWarningMax:F2}%."));
        }
        else if (measurement.Humidity < _thresholds.HumidityWarningMin)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Humidity",
                measurement.Humidity,
                _thresholds.HumidityWarningMin,
                AlertSeverity.Warning,
                $"Low humidity warning on sensor '{sensor.Name}': {measurement.Humidity:F2}% is below {_thresholds.HumidityWarningMin:F2}%."));
        }

        // Pressure checks
        if (measurement.Pressure > _thresholds.PressureWarningMax)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Pressure",
                measurement.Pressure,
                _thresholds.PressureWarningMax,
                AlertSeverity.Warning,
                $"High pressure warning on sensor '{sensor.Name}': {measurement.Pressure:F2} hPa exceeds {_thresholds.PressureWarningMax:F2} hPa."));
        }
        else if (measurement.Pressure < _thresholds.PressureWarningMin)
        {
            alerts.Add(CreateAlert(
                sensor,
                measurement,
                "Pressure",
                measurement.Pressure,
                _thresholds.PressureWarningMin,
                AlertSeverity.Warning,
                $"Low pressure warning on sensor '{sensor.Name}': {measurement.Pressure:F2} hPa is below {_thresholds.PressureWarningMin:F2} hPa."));
        }

        return alerts;
    }

    private static Alert CreateAlert(
        Sensor sensor,
        SensorMeasurement measurement,
        string metric,
        double value,
        double threshold,
        AlertSeverity severity,
        string message)
    {
        return new Alert
        {
            Id = Guid.NewGuid(),
            SensorId = sensor.Id,
            MeasurementId = measurement.Id,
            Metric = metric,
            Value = value,
            Threshold = threshold,
            Severity = severity,
            Message = message,
            TriggeredAt = measurement.MeasuredAt,
            IsAcknowledged = false
        };
    }
}
