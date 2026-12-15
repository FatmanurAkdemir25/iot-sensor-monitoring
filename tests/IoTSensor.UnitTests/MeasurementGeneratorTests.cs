using IoTSensor.Application.Options;
using IoTSensor.Application.Services;
using IoTSensor.Domain.Entities;
using Microsoft.Extensions.Options;

namespace IoTSensor.UnitTests;

public sealed class MeasurementGeneratorTests
{
    private static readonly SimulationOptions DefaultOptions = new()
    {
        IntervalSeconds = 5,
        Temperature = new MetricSimulationBounds { Min = -10, Max = 55, InitialMin = 18, InitialMax = 28, MaxStepDelta = 1.5 },
        Humidity = new MetricSimulationBounds { Min = 10, Max = 95, InitialMin = 35, InitialMax = 65, MaxStepDelta = 3.0 },
        Pressure = new MetricSimulationBounds { Min = 960, Max = 1050, InitialMin = 1005, InitialMax = 1020, MaxStepDelta = 1.2 }
    };

    private static Sensor CreateSensor() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Test Sensor",
        Type = "Environmental",
        Location = "Lab",
        IsActive = true
    };

    [Fact]
    public void GenerateNext_WithoutPreviousMeasurement_StaysWithinInitialBounds()
    {
        var generator = new MeasurementGenerator(Microsoft.Extensions.Options.Options.Create(DefaultOptions));
        var sensor = CreateSensor();

        for (var i = 0; i < 50; i++)
        {
            var measurement = generator.GenerateNext(sensor, previousMeasurement: null);

            Assert.Equal(sensor.Id, measurement.SensorId);
            Assert.InRange(measurement.Temperature, DefaultOptions.Temperature.InitialMin, DefaultOptions.Temperature.InitialMax);
            Assert.InRange(measurement.Humidity, DefaultOptions.Humidity.InitialMin, DefaultOptions.Humidity.InitialMax);
            Assert.InRange(measurement.Pressure, DefaultOptions.Pressure.InitialMin, DefaultOptions.Pressure.InitialMax);
        }
    }

    [Fact]
    public void GenerateNext_WithPreviousMeasurement_EvolvesGraduallyWithinMaxStepDelta()
    {
        var generator = new MeasurementGenerator(Microsoft.Extensions.Options.Options.Create(DefaultOptions));
        var sensor = CreateSensor();
        var previous = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = 24.0,
            Humidity = 50.0,
            Pressure = 1013.0,
            MeasuredAt = DateTime.UtcNow.AddSeconds(-5)
        };

        for (var i = 0; i < 100; i++)
        {
            var next = generator.GenerateNext(sensor, previous);

            Assert.True(Math.Abs(next.Temperature - previous.Temperature) <= DefaultOptions.Temperature.MaxStepDelta + 0.01);
            Assert.True(Math.Abs(next.Humidity - previous.Humidity) <= DefaultOptions.Humidity.MaxStepDelta + 0.01);
            Assert.True(Math.Abs(next.Pressure - previous.Pressure) <= DefaultOptions.Pressure.MaxStepDelta + 0.01);

            Assert.InRange(next.Temperature, DefaultOptions.Temperature.Min, DefaultOptions.Temperature.Max);
            Assert.InRange(next.Humidity, DefaultOptions.Humidity.Min, DefaultOptions.Humidity.Max);
            Assert.InRange(next.Pressure, DefaultOptions.Pressure.Min, DefaultOptions.Pressure.Max);

            previous = next;
        }
    }

    [Fact]
    public void GenerateNext_AtUpperBoundWithMaxPositiveRandom_ClampsToConfiguredMaximum()
    {
        // nextUnitRandom = 1.0 produces +MaxStepDelta
        var generator = new MeasurementGenerator(Microsoft.Extensions.Options.Options.Create(DefaultOptions), () => 1.0);
        var sensor = CreateSensor();
        var atMax = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = DefaultOptions.Temperature.Max,
            Humidity = DefaultOptions.Humidity.Max,
            Pressure = DefaultOptions.Pressure.Max
        };

        var next = generator.GenerateNext(sensor, atMax);

        Assert.Equal(DefaultOptions.Temperature.Max, next.Temperature);
        Assert.Equal(DefaultOptions.Humidity.Max, next.Humidity);
        Assert.Equal(DefaultOptions.Pressure.Max, next.Pressure);
    }

    [Fact]
    public void GenerateNext_AtLowerBoundWithMinNegativeRandom_ClampsToConfiguredMinimum()
    {
        // nextUnitRandom = 0.0 produces -MaxStepDelta
        var generator = new MeasurementGenerator(Microsoft.Extensions.Options.Options.Create(DefaultOptions), () => 0.0);
        var sensor = CreateSensor();
        var atMin = new SensorMeasurement
        {
            SensorId = sensor.Id,
            Temperature = DefaultOptions.Temperature.Min,
            Humidity = DefaultOptions.Humidity.Min,
            Pressure = DefaultOptions.Pressure.Min
        };

        var next = generator.GenerateNext(sensor, atMin);

        Assert.Equal(DefaultOptions.Temperature.Min, next.Temperature);
        Assert.Equal(DefaultOptions.Humidity.Min, next.Humidity);
        Assert.Equal(DefaultOptions.Pressure.Min, next.Pressure);
    }
}
