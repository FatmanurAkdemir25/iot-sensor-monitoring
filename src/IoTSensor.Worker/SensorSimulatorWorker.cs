using IoTSensor.Application.Interfaces;
using IoTSensor.Application.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace IoTSensor.Worker;

public sealed class SensorSimulatorWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<SimulationOptions> simulationOptions,
    ILogger<SensorSimulatorWorker> logger) : BackgroundService
{
    private readonly int _intervalSeconds = Math.Max(1, simulationOptions.Value.IntervalSeconds);

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("SensorSimulatorWorker is starting with simulation interval {IntervalSeconds}s.", _intervalSeconds);
        return base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Execute first simulation cycle immediately, then on every interval tick.
        await RunSimulationCycleAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_intervalSeconds));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await RunSimulationCycleAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("SensorSimulatorWorker received cancellation signal.");
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("SensorSimulatorWorker is stopping gracefully.");
        return base.StopAsync(cancellationToken);
    }

    private async Task RunSimulationCycleAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var measurementService = scope.ServiceProvider.GetRequiredService<IMeasurementService>();
            await measurementService.SimulateActiveSensorsAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Normal shutdown path
        }
        catch (Exception ex) when (ex is NpgsqlException or DbUpdateException)
        {
            logger.LogError(ex, "Database connectivity or persistence error during sensor simulation cycle.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during sensor simulation cycle.");
        }
    }
}
