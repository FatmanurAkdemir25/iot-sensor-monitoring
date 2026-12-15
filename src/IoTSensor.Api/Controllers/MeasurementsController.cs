using IoTSensor.Application.DTOs.Common;
using IoTSensor.Application.DTOs.Measurements;
using IoTSensor.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IoTSensor.Api.Controllers;

[ApiController]
[Route("api/sensors/{sensorId:guid}")]
[Produces("application/json")]
public sealed class MeasurementsController(IMeasurementService measurementService) : ControllerBase
{
    /// <summary>Manually records a new measurement for a sensor and evaluates alert thresholds.</summary>
    [HttpPost("measurements")]
    [ProducesResponseType(typeof(MeasurementResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeasurementResponseDto>> AddManual(
        Guid sensorId,
        [FromBody] CreateMeasurementRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var measurement = await measurementService.AddManualAsync(sensorId, request, cancellationToken);
        return CreatedAtAction(nameof(GetLatest), new { sensorId }, measurement);
    }

    /// <summary>Gets the most recent measurement for a sensor.</summary>
    [HttpGet("measurements/latest")]
    [ProducesResponseType(typeof(MeasurementResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeasurementResponseDto>> GetLatest(
        Guid sensorId,
        CancellationToken cancellationToken = default)
    {
        var latest = await measurementService.GetLatestAsync(sensorId, cancellationToken);
        return Ok(latest);
    }

    /// <summary>Gets paginated measurement history for a sensor within an optional UTC date range.</summary>
    [HttpGet("measurements")]
    [ProducesResponseType(typeof(PagedResultDto<MeasurementResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResultDto<MeasurementResponseDto>>> GetHistory(
        Guid sensorId,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var history = await measurementService.GetHistoryAsync(sensorId, from, to, page, pageSize, cancellationToken);
        return Ok(history);
    }

    /// <summary>Calculates min, max, average, and total count statistics for a sensor over a UTC date range.</summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(SensorStatisticsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SensorStatisticsResponseDto>> GetStatistics(
        Guid sensorId,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var toUtc = to ?? DateTime.UtcNow;
        var fromUtc = from ?? toUtc.AddHours(-24);

        var stats = await measurementService.GetStatisticsAsync(sensorId, fromUtc, toUtc, cancellationToken);
        return Ok(stats);
    }
}
