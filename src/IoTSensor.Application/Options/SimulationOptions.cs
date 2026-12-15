namespace IoTSensor.Application.Options;

public sealed class SimulationOptions
{
    public const string SectionName = "Simulation";

    public int IntervalSeconds { get; set; } = 5;
    public MetricSimulationBounds Temperature { get; set; } = new()
    {
        Min = -10.0,
        Max = 55.0,
        InitialMin = 18.0,
        InitialMax = 28.0,
        MaxStepDelta = 1.5
    };

    public MetricSimulationBounds Humidity { get; set; } = new()
    {
        Min = 10.0,
        Max = 95.0,
        InitialMin = 35.0,
        InitialMax = 65.0,
        MaxStepDelta = 3.0
    };

    public MetricSimulationBounds Pressure { get; set; } = new()
    {
        Min = 960.0,
        Max = 1050.0,
        InitialMin = 1005.0,
        InitialMax = 1020.0,
        MaxStepDelta = 1.2
    };
}

public sealed class MetricSimulationBounds
{
    public double Min { get; set; }
    public double Max { get; set; }
    public double InitialMin { get; set; }
    public double InitialMax { get; set; }
    public double MaxStepDelta { get; set; }
}
