namespace IoTSensor.Application.Options;

public sealed class AlertThresholdOptions
{
    public const string SectionName = "AlertThresholds";

    public double TemperatureWarningMax { get; set; } = 35.0;
    public double TemperatureCriticalMax { get; set; } = 40.0;
    public double TemperatureWarningMin { get; set; } = 5.0;

    public double HumidityWarningMax { get; set; } = 80.0;
    public double HumidityCriticalMax { get; set; } = 90.0;
    public double HumidityWarningMin { get; set; } = 20.0;

    public double PressureWarningMax { get; set; } = 1035.0;
    public double PressureWarningMin { get; set; } = 980.0;
}
