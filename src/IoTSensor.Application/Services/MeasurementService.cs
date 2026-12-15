using FluentValidation;
using IoTSensor.Application.DTOs.Common;
using IoTSensor.Application.DTOs.Measurements;
using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;
using IoTSensor.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace IoTSensor.Application.Services;

public sealed class MeasurementService(
    ISensorRepository sensorRepository,
    IMeasurementRepository measurementRepository,
    IAlertRepository alertRepository,
    IMeasurementGenerator measurementGenerator,
    IAlertEvaluator alertEvaluator,
    IStatisticsCalculator statisticsCalculator,
    IValidator<CreateMeasurementRequestDto> createValidator,
    ILogger<MeasurementService> logger) : IMeasurementService
{
    public async Task<MeasurementResponseDto> AddManualAsync(
        Guid sensorId,
        CreateMeasurementRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var sensor = await sensorRepository.GetByIdAsync(sensorId, cancellationToken)
            ?? throw new NotFoundException($"Sensor with ID '{sensorId}' was not found.");

        var measuredAtUtc = request.MeasuredAt.HasValue
            ? DateTime.SpecifyKind(request.MeasuredAt.Value.ToUniversalTime(), DateTimeKind.Utc)
            : DateTime.UtcNow;

        var measurement = new SensorMeasurement
        {
            Id = Guid.NewGuid(),
            SensorId = sensor.Id,
            Temperature = Math.Round(request.Temperature, 2),
            Humidity = Math.Round(request.Humidity, 2),
            Pressure = Math.Round(request.Pressure, 2),
            MeasuredAt = measuredAtUtc
        };

        await measurementRepository.AddAsync(measurement, cancellationToken);

        logger.LogInformation(
            "Recorded manual measurement {MeasurementId} for sensor {SensorId} ('{SensorName}'): Temp={Temperature}°C, Humidity={Humidity}%, Pressure={Pressure}hPa.",
            measurement.Id, sensor.Id, sensor.Name, measurement.Temperature, measurement.Humidity, measurement.Pressure);

        var alerts = alertEvaluator.Evaluate(sensor, measurement);
        if (alerts.Count > 0)
        {
            await alertRepository.AddRangeAsync(alerts, cancellationToken);
            foreach (var alert in alerts)
            {
                logger.LogWarning("Alert triggered [{Severity}] for sensor {SensorId}: {Message}",
                    alert.Severity, sensor.Id, alert.Message);
            }
        }

        return MapToDto(measurement);
    }

    public async Task<MeasurementResponseDto> GetLatestAsync(Guid sensorId, CancellationToken cancellationToken = default)
    {
        if (!await sensorRepository.ExistsAsync(sensorId, cancellationToken))
        {
            throw new NotFoundException($"Sensor with ID '{sensorId}' was not found.");
        }

        var latest = await measurementRepository.GetLatestBySensorIdAsync(sensorId, cancellationToken)
            ?? throw new NotFoundException($"No measurements found for sensor '{sensorId}'.");

        return MapToDto(latest);
    }

    public async Task<PagedResultDto<MeasurementResponseDto>> GetHistoryAsync(
        Guid sensorId,
        DateTime? from,
        DateTime? to,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!await sensorRepository.ExistsAsync(sensorId, cancellationToken))
        {
            throw new NotFoundException($"Sensor with ID '{sensorId}' was not found.");
        }

        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            throw new BadRequestException("'from' date must be earlier than or equal to 'to' date.");
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = await measurementRepository.GetHistoryAsync(sensorId, from, to, page, pageSize, cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<MeasurementResponseDto>(
            items.Select(MapToDto).ToList(),
            page,
            pageSize,
            totalCount,
            totalPages);
    }

    public async Task<SensorStatisticsResponseDto> GetStatisticsAsync(
        Guid sensorId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        var sensor = await sensorRepository.GetByIdAsync(sensorId, cancellationToken)
            ?? throw new NotFoundException($"Sensor with ID '{sensorId}' was not found.");

        var fromUtc = DateTime.SpecifyKind(from.ToUniversalTime(), DateTimeKind.Utc);
        var toUtc = DateTime.SpecifyKind(to.ToUniversalTime(), DateTimeKind.Utc);

        if (fromUtc > toUtc)
        {
            throw new BadRequestException("'from' date must be earlier than or equal to 'to' date.");
        }

        var measurements = await measurementRepository.GetByRangeAsync(sensorId, fromUtc, toUtc, cancellationToken);
        logger.LogInformation(
            "Calculated statistics for sensor {SensorId} ('{SensorName}') over [{From:O}..{To:O}] with {Count} measurements.",
            sensor.Id, sensor.Name, fromUtc, toUtc, measurements.Count);

        return statisticsCalculator.Calculate(sensor, fromUtc, toUtc, measurements);
    }

    public async Task<int> SimulateActiveSensorsAsync(CancellationToken cancellationToken = default)
    {
        var activeSensors = await sensorRepository.GetAllAsync(isActive: true, cancellationToken);
        if (activeSensors.Count == 0)
        {
            logger.LogWarning("No active sensors found for simulation cycle.");
            return 0;
        }

        var latestBySensor = await measurementRepository.GetLatestForSensorsAsync(
            activeSensors.Select(s => s.Id),
            cancellationToken);

        var nowUtc = DateTime.UtcNow;
        var generatedMeasurements = new List<SensorMeasurement>(activeSensors.Count);
        var triggeredAlerts = new List<Alert>();

        foreach (var sensor in activeSensors)
        {
            latestBySensor.TryGetValue(sensor.Id, out var previous);
            var next = measurementGenerator.GenerateNext(sensor, previous, nowUtc);
            generatedMeasurements.Add(next);

            var alerts = alertEvaluator.Evaluate(sensor, next);
            if (alerts.Count > 0)
            {
                triggeredAlerts.AddRange(alerts);
            }
        }

        await measurementRepository.AddRangeAsync(generatedMeasurements, cancellationToken);

        if (triggeredAlerts.Count > 0)
        {
            await alertRepository.AddRangeAsync(triggeredAlerts, cancellationToken);
            foreach (var alert in triggeredAlerts)
            {
                logger.LogWarning("Simulated measurement triggered alert [{Severity}] for sensor {SensorId}: {Message}",
                    alert.Severity, alert.SensorId, alert.Message);
            }
        }

        logger.LogInformation(
            "Simulated {MeasurementCount} measurements across active sensors ({AlertCount} alerts triggered).",
            generatedMeasurements.Count, triggeredAlerts.Count);

        return generatedMeasurements.Count;
    }

    private static MeasurementResponseDto MapToDto(SensorMeasurement m) =>
        new(m.Id, m.SensorId, m.Temperature, m.Humidity, m.Pressure, m.MeasuredAt);
}
