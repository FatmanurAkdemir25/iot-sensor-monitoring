using FluentValidation;
using IoTSensor.Application.DTOs.Sensors;

namespace IoTSensor.Application.Validators;

public sealed class CreateSensorRequestValidator : AbstractValidator<CreateSensorRequestDto>
{
    public CreateSensorRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Sensor name is required.")
            .MinimumLength(2).WithMessage("Sensor name must be at least 2 characters.")
            .MaximumLength(100).WithMessage("Sensor name cannot exceed 100 characters.");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Sensor type is required.")
            .MinimumLength(2).WithMessage("Sensor type must be at least 2 characters.")
            .MaximumLength(50).WithMessage("Sensor type cannot exceed 50 characters.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Sensor location is required.")
            .MinimumLength(2).WithMessage("Sensor location must be at least 2 characters.")
            .MaximumLength(150).WithMessage("Sensor location cannot exceed 150 characters.");
    }
}

public sealed class UpdateSensorRequestValidator : AbstractValidator<UpdateSensorRequestDto>
{
    public UpdateSensorRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Sensor name is required.")
            .MinimumLength(2).WithMessage("Sensor name must be at least 2 characters.")
            .MaximumLength(100).WithMessage("Sensor name cannot exceed 100 characters.");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Sensor type is required.")
            .MinimumLength(2).WithMessage("Sensor type must be at least 2 characters.")
            .MaximumLength(50).WithMessage("Sensor type cannot exceed 50 characters.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Sensor location is required.")
            .MinimumLength(2).WithMessage("Sensor location must be at least 2 characters.")
            .MaximumLength(150).WithMessage("Sensor location cannot exceed 150 characters.");
    }
}
