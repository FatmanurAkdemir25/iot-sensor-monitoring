using IoTSensor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IoTSensor.Infrastructure.Persistence.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("alerts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id");

        builder.Property(a => a.SensorId)
            .HasColumnName("sensor_id")
            .IsRequired();

        builder.Property(a => a.MeasurementId)
            .HasColumnName("measurement_id")
            .IsRequired();

        builder.Property(a => a.Metric)
            .HasColumnName("metric")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Value)
            .HasColumnName("value")
            .IsRequired();

        builder.Property(a => a.Threshold)
            .HasColumnName("threshold")
            .IsRequired();

        builder.Property(a => a.Severity)
            .HasColumnName("severity")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.Message)
            .HasColumnName("message")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(a => a.TriggeredAt)
            .HasColumnName("triggered_at")
            .IsRequired();

        builder.Property(a => a.IsAcknowledged)
            .HasColumnName("is_acknowledged")
            .HasDefaultValue(false);

        // TimescaleDB does not allow foreign keys referencing hypertables; keep measurement_id indexed instead.
        builder.HasIndex(a => a.MeasurementId)
            .HasDatabaseName("ix_alerts_measurement_id");

        builder.HasIndex(a => new { a.SensorId, a.TriggeredAt })
            .HasDatabaseName("ix_alerts_sensor_id_triggered_at");

        builder.HasIndex(a => a.IsAcknowledged)
            .HasDatabaseName("ix_alerts_is_acknowledged");
    }
}
