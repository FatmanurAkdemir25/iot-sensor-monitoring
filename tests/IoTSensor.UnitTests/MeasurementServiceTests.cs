using FluentValidation;
using IoTSensor.Application.DTOs.Measurements;
using IoTSensor.Application.Interfaces;
using IoTSensor.Application.Options;
using IoTSensor.Application.Services;
using IoTSensor.Application.Validators;
using IoTSensor.Domain.Entities;
using IoTSensor.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace IoTSensor.UnitTests;

public sealed class MeasurementServiceTests
{
    private readonly Mock<ISensorRepository> _sensorRepositoryMock = new();
    private readonly Mock<IMeasurementRepository> _measurementRepositoryMock = new();
    private readonly Mock<IAlertRepository> _alertRepositoryMock = new();
    private readonly MeasurementService _service;

    public MeasurementServiceTests()
    {
        var simOptions = Microsoft.Extensions.Options.Options.Create(new SimulationOptions());
        var alertOptions = Microsoft.Extensions.Options.Options.Create(new AlertThresholdOptions());

        _service = new MeasurementService(
            _sensorRepositoryMock.Object,
            _measurementRepositoryMock.Object,
            _alertRepositoryMock.Object,
            new MeasurementGenerator(simOptions),
            new AlertEvaluator(alertOptions),
            new StatisticsCalculator(),
            new CreateMeasurementRequestValidator(),
            NullLogger<MeasurementService>.Instance);
    }

    [Fact]
    public async Task AddManualAsync_WithHighTemperature_PersistsMeasurementAndTriggersAlert()
    {
        var sensor = new Sensor { Id = Guid.NewGuid(), Name = "Server Room", Type = "Env", Location = "DC1", IsActive = true };
        _sensorRepositoryMock.Setup(r => r.GetByIdAsync(sensor.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sensor);

        var request = new CreateMeasurementRequestDto(Temperature: 43.2, Humidity: 50.0, Pressure: 1012.0);

        var result = await _service.AddManualAsync(sensor.Id, request);

        Assert.Equal(43.2, result.Temperature);
        _measurementRepositoryMock.Verify(r => r.AddAsync(It.IsAny<SensorMeasurement>(), It.IsAny<CancellationToken>()), Times.Once);
        _alertRepositoryMock.Verify(
            r => r.AddRangeAsync(It.Is<IEnumerable<Alert>>(a => a.Any(x => x.Metric == "Temperature")), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AddManualAsync_WhenSensorNotFound_ThrowsNotFoundException()
    {
        var missingId = Guid.NewGuid();
        _sensorRepositoryMock.Setup(r => r.GetByIdAsync(missingId, It.IsAny<CancellationToken>())).ReturnsAsync((Sensor?)null);

        var request = new CreateMeasurementRequestDto(22.0, 45.0, 1013.0);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.AddManualAsync(missingId, request));
    }

    [Fact]
    public async Task AddManualAsync_WithInvalidHumidity_ThrowsValidationException()
    {
        var request = new CreateMeasurementRequestDto(22.0, 150.0, 1013.0);

        await Assert.ThrowsAsync<ValidationException>(() => _service.AddManualAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task GetHistoryAsync_WhenFromIsAfterTo_ThrowsBadRequestException()
    {
        var sensorId = Guid.NewGuid();
        _sensorRepositoryMock.Setup(r => r.ExistsAsync(sensorId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var now = DateTime.UtcNow;
        await Assert.ThrowsAsync<BadRequestException>(() => _service.GetHistoryAsync(sensorId, now, now.AddHours(-1)));
    }

    [Fact]
    public async Task SimulateActiveSensorsAsync_WithTwoActiveSensors_GeneratesAndSavesTwoMeasurements()
    {
        var sensors = new List<Sensor>
        {
            new() { Id = Guid.NewGuid(), Name = "Sensor A", Type = "Env", Location = "Zone 1", IsActive = true },
            new() { Id = Guid.NewGuid(), Name = "Sensor B", Type = "Env", Location = "Zone 2", IsActive = true }
        };

        _sensorRepositoryMock.Setup(r => r.GetAllAsync(true, It.IsAny<CancellationToken>())).ReturnsAsync(sensors);
        _measurementRepositoryMock
            .Setup(r => r.GetLatestForSensorsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, SensorMeasurement>());

        var count = await _service.SimulateActiveSensorsAsync();

        Assert.Equal(2, count);
        _measurementRepositoryMock.Verify(
            r => r.AddRangeAsync(It.Is<IEnumerable<SensorMeasurement>>(m => m.Count() == 2), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
