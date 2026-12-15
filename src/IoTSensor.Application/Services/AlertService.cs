using IoTSensor.Application.DTOs.Alerts;
using IoTSensor.Application.DTOs.Common;
using IoTSensor.Application.Interfaces;
using IoTSensor.Domain.Entities;
using IoTSensor.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace IoTSensor.Application.Services;

public sealed class AlertService(
    IAlertRepository alertRepository,
    ILogger<AlertService> logger) : IAlertService
{
    public async Task<PagedResultDto<AlertResponseDto>> GetAlertsAsync(
        Guid? sensorId = null,
        bool? isAcknowledged = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = await alertRepository.GetAlertsAsync(sensorId, isAcknowledged, page, pageSize, cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<AlertResponseDto>(
            items.Select(MapToDto).ToList(),
            page,
            pageSize,
            totalCount,
            totalPages);
    }

    public async Task<AlertResponseDto> AcknowledgeAsync(Guid alertId, CancellationToken cancellationToken = default)
    {
        var alert = await alertRepository.GetByIdAsync(alertId, cancellationToken)
            ?? throw new NotFoundException($"Alert with ID '{alertId}' was not found.");

        if (!alert.IsAcknowledged)
        {
            alert.IsAcknowledged = true;
            await alertRepository.UpdateAsync(alert, cancellationToken);
            logger.LogInformation("Acknowledged alert {AlertId} for sensor {SensorId}.", alert.Id, alert.SensorId);
        }

        return MapToDto(alert);
    }

    private static AlertResponseDto MapToDto(Alert a) =>
        new(
            a.Id,
            a.SensorId,
            a.Sensor?.Name ?? string.Empty,
            a.MeasurementId,
            a.Metric,
            a.Value,
            a.Threshold,
            a.Severity.ToString(),
            a.Message,
            a.TriggeredAt,
            a.IsAcknowledged);
}
