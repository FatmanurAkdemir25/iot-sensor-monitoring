using FluentValidation;
using IoTSensor.Application.DTOs.Sensors;
using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;
using IoTSensor.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace IoTSensor.Application.Services;

public sealed class SensorService(
    ISensorRepository sensorRepository,
    IValidator<CreateSensorRequestDto> createValidator,
    IValidator<UpdateSensorRequestDto> updateValidator,
    ILogger<SensorService> logger) : ISensorService
{
    public async Task<IReadOnlyList<SensorResponseDto>> GetAllAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var sensors = await sensorRepository.GetAllAsync(isActive, cancellationToken);
        logger.LogInformation("Retrieved {Count} sensors (isActive filter: {IsActive}).", sensors.Count, isActive);
        return sensors.Select(MapToDto).ToList();
    }

    public async Task<SensorResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sensor = await sensorRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Sensor with ID '{id}' was not found.");

        return MapToDto(sensor);
    }

    public async Task<SensorResponseDto> CreateAsync(CreateSensorRequestDto request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var sensor = new Sensor
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Type = request.Type.Trim(),
            Location = request.Location.Trim(),
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await sensorRepository.AddAsync(sensor, cancellationToken);
        logger.LogInformation("Created sensor {SensorId} ('{SensorName}', Type: {SensorType}, Active: {IsActive}).",
            sensor.Id, sensor.Name, sensor.Type, sensor.IsActive);

        return MapToDto(sensor);
    }

    public async Task<SensorResponseDto> UpdateAsync(Guid id, UpdateSensorRequestDto request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var sensor = await sensorRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Sensor with ID '{id}' was not found.");

        sensor.Name = request.Name.Trim();
        sensor.Type = request.Type.Trim();
        sensor.Location = request.Location.Trim();
        sensor.IsActive = request.IsActive;
        sensor.UpdatedAt = DateTime.UtcNow;

        await sensorRepository.UpdateAsync(sensor, cancellationToken);
        logger.LogInformation("Updated sensor {SensorId} ('{SensorName}', Active: {IsActive}).",
            sensor.Id, sensor.Name, sensor.IsActive);

        return MapToDto(sensor);
    }

    public async Task<SensorResponseDto> SetStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var sensor = await sensorRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Sensor with ID '{id}' was not found.");

        sensor.IsActive = isActive;
        sensor.UpdatedAt = DateTime.UtcNow;

        await sensorRepository.UpdateAsync(sensor, cancellationToken);
        logger.LogInformation("Changed status of sensor {SensorId} ('{SensorName}') to Active={IsActive}.",
            sensor.Id, sensor.Name, sensor.IsActive);

        return MapToDto(sensor);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sensor = await sensorRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Sensor with ID '{id}' was not found.");

        await sensorRepository.DeleteAsync(sensor, cancellationToken);
        logger.LogInformation("Deleted sensor {SensorId} ('{SensorName}').", sensor.Id, sensor.Name);
    }

    private static SensorResponseDto MapToDto(Sensor sensor) =>
        new(
            sensor.Id,
            sensor.Name,
            sensor.Type,
            sensor.Location,
            sensor.IsActive,
            sensor.CreatedAt,
            sensor.UpdatedAt);
}
