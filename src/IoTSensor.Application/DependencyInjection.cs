using FluentValidation;
using IoTSensor.Application.Interfaces;
using IoTSensor.Application.Options;
using IoTSensor.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IoTSensor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SimulationOptions>(configuration.GetSection(SimulationOptions.SectionName));
        services.Configure<AlertThresholdOptions>(configuration.GetSection(AlertThresholdOptions.SectionName));

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddSingleton<IMeasurementGenerator, MeasurementGenerator>();
        services.AddSingleton<IAlertEvaluator, AlertEvaluator>();
        services.AddSingleton<IStatisticsCalculator, StatisticsCalculator>();

        services.AddScoped<ISensorService, SensorService>();
        services.AddScoped<IMeasurementService, MeasurementService>();
        services.AddScoped<IAlertService, AlertService>();

        return services;
    }
}
