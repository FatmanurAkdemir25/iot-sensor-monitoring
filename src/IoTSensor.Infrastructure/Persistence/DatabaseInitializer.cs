using IoTSensor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IoTSensor.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, bool seedSampleSensors = true, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseInitializer));

        const int maxRetries = 10;
        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                logger.LogInformation("Applying database migrations (attempt {Attempt}/{MaxRetries})...", attempt, maxRetries);
                await dbContext.Database.MigrateAsync(cancellationToken);
                logger.LogInformation("Database migrations applied successfully.");

                if (seedSampleSensors && !await dbContext.Sensors.AnyAsync(cancellationToken))
                {
                    logger.LogInformation("No sensors found in database. Seeding initial demo sensors...");
                    var now = DateTime.UtcNow;
                    var seedSensors = new[]
                    {
                        new Sensor
                        {
                            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                            Name = "Server Room Alpha",
                            Type = "Environmental",
                            Location = "Data Center - Rack A1",
                            IsActive = true,
                            CreatedAt = now
                        },
                        new Sensor
                        {
                            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                            Name = "Warehouse North",
                            Type = "Climate",
                            Location = "Building B - Zone 2",
                            IsActive = true,
                            CreatedAt = now
                        },
                        new Sensor
                        {
                            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                            Name = "Boiler Room Sensor",
                            Type = "Industrial",
                            Location = "Basement - Unit 4",
                            IsActive = true,
                            CreatedAt = now
                        },
                        new Sensor
                        {
                            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                            Name = "Backup Lab Sensor",
                            Type = "Environmental",
                            Location = "Floor 3 - Lab C",
                            IsActive = false,
                            CreatedAt = now
                        }
                    };

                    await dbContext.Sensors.AddRangeAsync(seedSensors, cancellationToken);
                    await dbContext.SaveChangesAsync(cancellationToken);
                    logger.LogInformation("Seeded {Count} initial demo sensors.", seedSensors.Length);
                }

                return;
            }
            catch (Exception ex) when (attempt < maxRetries)
            {
                logger.LogError(ex, "Database connection or migration failed on attempt {Attempt}/{MaxRetries}. Retrying in 3 seconds...", attempt, maxRetries);
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
        }

        // Final attempt throws so startup fails visibly with detailed error
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
