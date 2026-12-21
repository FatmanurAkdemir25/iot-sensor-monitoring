# AGENTS.md — IoT Sensor Monitoring Web API (.NET 10)

This file defines the architecture, coding conventions, and rules for AI assistants and contributors working on this repository.

## Project Overview
A .NET 10 IoT Sensor Monitoring system consisting of:
- **ASP.NET Core Web API (`IoTSensor.Api`)** for managing sensors, recording/querying measurements, viewing statistics, and tracking alerts.
- **Worker Service (`IoTSensor.Worker`)** that periodically generates realistic, gradually changing measurements for active sensors.
- **PostgreSQL + TimescaleDB** managed via **EF Core Code-First** and migrations (`sensor_measurements` is converted into a TimescaleDB hypertable partitioned by `measured_at`).
- **Grafana** provisioned with a PostgreSQL datasource, real-time monitoring dashboard, and alerting rules.
- **Docker Compose** to start PostgreSQL, API, Worker, and Grafana with `docker compose up -d`.

## Architecture (Clean Architecture)
```text
src/
  IoTSensor.Domain/          # Entities (Sensor, SensorMeasurement, Alert), enums, domain exceptions (no external deps)
  IoTSensor.Application/     # DTOs, interfaces, service implementations, validators, options models
  IoTSensor.Infrastructure/  # EF Core DbContext, entity configurations, migrations, repositories, persistence DI
  IoTSensor.Api/             # Thin controllers, OpenAPI + Scalar, Serilog, IExceptionHandler (ProblemDetails)
  IoTSensor.Worker/          # BackgroundService sensor simulator, Serilog, shared Application/Infrastructure DI
tests/
  IoTSensor.UnitTests/       # xUnit tests for simulation logic, statistics, and threshold/alert evaluation
grafana/
  provisioning/              # Auto-provisioned PostgreSQL datasource, dashboard provider, alert rules
  dashboards/                # Exported Grafana dashboard JSON
```

### Dependency Rules
- `Domain` has zero dependencies on other projects or EF Core.
- `Application` depends only on `Domain`.
- `Infrastructure` depends on `Application` and `Domain`.
- `Api` and `Worker` depend on `Application` and `Infrastructure` (composition roots).
- Controllers must stay thin: delegate all business logic to Application services.

## Coding Conventions & Rules
- **Language:** All code identifiers (classes, methods, properties, variables, database tables/columns, comments, commit messages) MUST be in **English**.
- **.NET Version:** Strictly target `net10.0` (pinned via `global.json`).
- **DTOs Only:** Never expose EF Core entities directly in API requests or responses. Always map to/from DTOs.
- **Validation:** Validate all incoming API request DTOs using FluentValidation (or DataAnnotations) and return RFC 7807 `ProblemDetails` (`400 Bad Request`) on validation failures.
- **Error Handling:** Use `IExceptionHandler` globally to map domain exceptions (`NotFoundException`, `ValidationException`, etc.) and unexpected errors to `ProblemDetails`.
- **Configuration:** Never hardcode simulation intervals, realistic value bounds, or alert thresholds. Read them from `appsettings.json` using the Options pattern (`IOptions<SimulationOptions>`, `IOptions<AlertThresholdOptions>`).
- **Secrets:** Never commit passwords, connection strings, or `.env`. Only `.env.example` belongs in Git.
- **Logging:** Use **Serilog** across both API and Worker with structured logging and proper levels (`Information`, `Warning`, `Error`). Log API requests, sensor/measurement operations, alert triggers, Worker lifecycle/errors, and database connection issues.
- **Database:** Use EF Core Code-First with PostgreSQL + TimescaleDB (`Npgsql.EntityFrameworkCore.PostgreSQL`). Store timestamps in UTC (`DateTime` / `DateTimeOffset` UTC). Keep `sensor_measurements` as a TimescaleDB hypertable with composite PK `(id, measured_at)` and composite index `(sensor_id, measured_at)`. Avoid outgoing foreign keys from other tables into hypertables (keep `alerts.measurement_id` indexed instead).
- **Simulation Behavior:** Worker-generated values must evolve gradually from each sensor's latest measurement (bounded random walk / drift), not purely random jumps.

## Useful Commands
```bash
# Build & test
dotnet build
dotnet test

# EF Core migrations
dotnet ef migrations add <MigrationName> --project src/IoTSensor.Infrastructure --startup-project src/IoTSensor.Api
dotnet ef database update --project src/IoTSensor.Infrastructure --startup-project src/IoTSensor.Api

# Run full stack
docker compose up -d --build
```
