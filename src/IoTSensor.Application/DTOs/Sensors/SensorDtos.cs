namespace IoTSensor.Application.DTOs.Sensors;

public sealed record SensorResponseDto(
    Guid Id,
    string Name,
    string Type,
    string Location,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record CreateSensorRequestDto(
    string Name,
    string Type,
    string Location,
    bool IsActive = true);

public sealed record UpdateSensorRequestDto(
    string Name,
    string Type,
    string Location,
    bool IsActive);

public sealed record UpdateSensorStatusRequestDto(
    bool IsActive);
