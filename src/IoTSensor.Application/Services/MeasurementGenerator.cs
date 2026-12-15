using IoTSensor.Application.Interfaces;
using IoTSensor.Application.Options;
using IoTSensor.Domain.Entities;
using Microsoft.Extensions.Options;

namespace IoTSensor.Application.Services;

public sealed class MeasurementGenerator : IMeasurementGenerator
{
    private readonly SimulationOptions _options;
    private readonly Func<double> _nextUnitRandom;

    public MeasurementGenerator(IOptions<SimulationOptions> options)
        : this(options, () => Random.Shared.NextDouble())
    {
    }

    public MeasurementGenerator(IOptions<SimulationOptions> options, Func<double> nextUnitRandom)
    {
        _options = options.Value;
        _nextUnitRandom = nextUnitRandom;
    }

    public SensorMeasurement GenerateNext(Sensor sensor, SensorMeasurement? previousMeasurement, DateTime? timestampUtc = null)
    {
        var temperature = previousMeasurement is null
            ? GenerateInitial(_options.Temperature)
            : GenerateGradualStep(previousMeasurement.Temperature, _options.Temperature);

        var humidity = previousMeasurement is null
            ? GenerateInitial(_options.Humidity)
            : GenerateGradualStep(previousMeasurement.Humidity, _options.Humidity);

        var pressure = previousMeasurement is null
            ? GenerateInitial(_options.Pressure)
            : GenerateGradualStep(previousMeasurement.Pressure, _options.Pressure);

        return new SensorMeasurement
        {
            Id = Guid.NewGuid(),
            SensorId = sensor.Id,
            Temperature = Math.Round(temperature, 2),
            Humidity = Math.Round(humidity, 2),
            Pressure = Math.Round(pressure, 2),
            MeasuredAt = timestampUtc ?? DateTime.UtcNow
        };
    }

    private double GenerateInitial(MetricSimulationBounds bounds)
    {
        var value = bounds.InitialMin + (_nextUnitRandom() * (bounds.InitialMax - bounds.InitialMin));
        return Math.Clamp(value, bounds.Min, bounds.Max);
    }

    private double GenerateGradualStep(double previousValue, MetricSimulationBounds bounds)
    {
        // Map [0, 1) -> [-MaxStepDelta, +MaxStepDelta]
        var delta = ((_nextUnitRandom() * 2.0) - 1.0) * bounds.MaxStepDelta;
        var next = previousValue + delta;
        return Math.Clamp(next, bounds.Min, bounds.Max);
    }
}
