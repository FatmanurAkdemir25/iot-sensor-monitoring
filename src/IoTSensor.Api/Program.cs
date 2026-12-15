using IoTSensor.Api.Middleware;
using IoTSensor.Application;
using IoTSensor.Infrastructure;
using IoTSensor.Infrastructure.Persistence;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting IoTSensor.Api...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddApplication(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    var app = builder.Build();

    app.UseExceptionHandler();

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.GetLevel = (httpContext, elapsed, ex) =>
        {
            if (ex is not null || httpContext.Response.StatusCode >= 500)
                return LogEventLevel.Error;
            if (httpContext.Response.StatusCode >= 400)
                return LogEventLevel.Warning;
            return LogEventLevel.Information;
        };
    });

    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("IoT Sensor Monitoring API")
            .WithTheme(ScalarTheme.Purple);
    });

    app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();

    app.MapGet("/health", async (AppDbContext dbContext, ILogger<Program> logger, CancellationToken ct) =>
    {
        try
        {
            var canConnect = await dbContext.Database.CanConnectAsync(ct);
            if (!canConnect)
            {
                logger.LogError("Health check failed: cannot connect to PostgreSQL.");
                return Results.Problem(
                    title: "Database Unhealthy",
                    detail: "Unable to connect to PostgreSQL database.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            return Results.Ok(new { status = "Healthy", timestampUtc = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Health check failed with database exception.");
            return Results.Problem(
                title: "Database Unhealthy",
                detail: "Database connectivity check threw an exception.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }).WithTags("Health");

    app.MapControllers();

    await DatabaseInitializer.InitializeAsync(app.Services);

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "IoTSensor.Api terminated unexpectedly.");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
