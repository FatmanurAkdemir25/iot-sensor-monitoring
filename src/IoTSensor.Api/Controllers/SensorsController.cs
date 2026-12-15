using IoTSensor.Application.DTOs.Sensors;
using IoTSensor.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IoTSensor.Api.Controllers;

[ApiController]
[Route("api/sensors")]
[Produces("application/json")]
public sealed class SensorsController(ISensorService sensorService) : ControllerBase
{
    /// <summary>Lists all sensors, optionally filtered by active status.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SensorResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SensorResponseDto>>> GetAll(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var sensors = await sensorService.GetAllAsync(isActive, cancellationToken);
        return Ok(sensors);
    }

    /// <summary>Gets a sensor by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SensorResponseDto>> GetById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var sensor = await sensorService.GetByIdAsync(id, cancellationToken);
        return Ok(sensor);
    }

    /// <summary>Creates a new sensor.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SensorResponseDto>> Create(
        [FromBody] CreateSensorRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var created = await sensorService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Updates an existing sensor.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SensorResponseDto>> Update(
        Guid id,
        [FromBody] UpdateSensorRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var updated = await sensorService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    /// <summary>Activates or deactivates a sensor.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SensorResponseDto>> SetStatus(
        Guid id,
        [FromBody] UpdateSensorStatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var updated = await sensorService.SetStatusAsync(id, request.IsActive, cancellationToken);
        return Ok(updated);
    }

    /// <summary>Deletes a sensor and its associated measurements and alerts.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await sensorService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
