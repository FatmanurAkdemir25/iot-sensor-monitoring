using FluentValidation;
using IoTSensor.Application.DTOs.Measurements;

namespace IoTSensor.Application.Validators;

public sealed class CreateMeasurementRequestValidator : AbstractValidator<CreateMeasurementRequestDto>
{
    public CreateMeasurementRequestValidator()
    {
        RuleFor(x => x.Temperature)
            .InclusiveBetween(-100.0, 150.0)
            .WithMessage("Temperature must be between -100°C and 150°C.");

        RuleFor(x => x.Humidity)
            .InclusiveBetween(0.0, 100.0)
            .WithMessage("Humidity must be between 0% and 100%.");

        RuleFor(x => x.Pressure)
            .InclusiveBetween(800.0, 1200.0)
            .WithMessage("Pressure must be between 800 hPa and 1200 hPa.");

        RuleFor(x => x.MeasuredAt)
            .Must(dt => !dt.HasValue || dt.Value.ToUniversalTime() <= DateTime.UtcNow.AddMinutes(5))
            .WithMessage("MeasuredAt cannot be more than 5 minutes in the future.");
    }
}
