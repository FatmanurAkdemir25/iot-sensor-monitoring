using IoTSensor.Application.DTOs.Measurements;
using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;

namespace IoTSensor.Application.Services;

public sealed class StatisticsCalculator : IStatisticsCalculator
{
    public SensorStatisticsResponseDto Calculate(
        Sensor sensor,
        DateTime from,
        DateTime to,
        IReadOnlyCollection<SensorMeasurement> measurements)
    {
        if (measurements.Count == 0)
        {
            var empty = new MetricSummaryDto(null, null, null);
            return new SensorStatisticsResponseDto(
                sensor.Id,
                sensor.Name,
                from,
                to,
                0,
                empty,
                empty,
                empty);
        }

        return new SensorStatisticsResponseDto(
            sensor.Id,
            sensor.Name,
            from,
            to,
            measurements.Count,
            Summarize(measurements.Select(m => m.Temperature)),
            Summarize(measurements.Select(m => m.Humidity)),
            Summarize(measurements.Select(m => m.Pressure)));
    }

    private static MetricSummaryDto Summarize(IEnumerable<double> values)
    {
        var list = values.ToList();
        return new MetricSummaryDto(
            Math.Round(list.Min(), 2),
            Math.Round(list.Max(), 2),
            Math.Round(list.Average(), 2));
    }
}
