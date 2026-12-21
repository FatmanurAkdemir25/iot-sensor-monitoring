using IoTSensor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IoTSensor.Infrastructure.Persistence.Configurations;

public class SensorMeasurementConfiguration : IEntityTypeConfiguration<SensorMeasurement>
{
    public void Configure(EntityTypeBuilder<SensorMeasurement> builder)
    {
        builder.ToTable("sensor_measurements");

        // Composite PK includes partitioning column (measured_at) required by TimescaleDB hypertables
        builder.HasKey(m => new { m.Id, m.MeasuredAt });

        builder.Property(m => m.Id)
            .HasColumnName("id");

        builder.Property(m => m.SensorId)
            .HasColumnName("sensor_id")
            .IsRequired();

        builder.Property(m => m.Temperature)
            .HasColumnName("temperature")
            .IsRequired();

        builder.Property(m => m.Humidity)
            .HasColumnName("humidity")
            .IsRequired();

        builder.Property(m => m.Pressure)
            .HasColumnName("pressure")
            .IsRequired();

        builder.Property(m => m.MeasuredAt)
            .HasColumnName("measured_at")
            .IsRequired();

        builder.HasIndex(m => new { m.SensorId, m.MeasuredAt })
            .HasDatabaseName("ix_sensor_measurements_sensor_id_measured_at");

        builder.HasIndex(m => m.MeasuredAt)
            .HasDatabaseName("ix_sensor_measurements_measured_at");
    }
}
