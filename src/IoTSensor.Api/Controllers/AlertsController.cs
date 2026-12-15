using IoTSensor.Application.DTOs.Alerts;
using IoTSensor.Application.DTOs.Common;
using IoTSensor.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IoTSensor.Api.Controllers;

[ApiController]
[Route("api/alerts")]
[Produces("application/json")]
public sealed class AlertsController(IAlertService alertService) : ControllerBase
{
    /// <summary>Lists threshold alerts with optional filtering by sensor and acknowledgement status.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<AlertResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<AlertResponseDto>>> GetAlerts(
        [FromQuery] Guid? sensorId = null,
        [FromQuery] bool? isAcknowledged = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var alerts = await alertService.GetAlertsAsync(sensorId, isAcknowledged, page, pageSize, cancellationToken);
        return Ok(alerts);
    }

    /// <summary>Marks an alert as acknowledged.</summary>
    [HttpPatch("{alertId:guid}/acknowledge")]
    [ProducesResponseType(typeof(AlertResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertResponseDto>> Acknowledge(
        Guid alertId,
        CancellationToken cancellationToken = default)
    {
        var alert = await alertService.AcknowledgeAsync(alertId, cancellationToken);
        return Ok(alert);
    }
}
