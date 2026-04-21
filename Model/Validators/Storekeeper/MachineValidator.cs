using FluentValidation;
using Model.Models.Storekeeper;

namespace Model.Validators.Storekeeper;

public class MachineValidator : AbstractValidator<Machine>
{
    public MachineValidator()
    {
        RuleFor(x => x.SerialNumber)
            .NotEmpty().WithMessage("Serial number is required")
            .MaximumLength(10).WithMessage("Serial number must not exceed 10 characters")
            .Matches(@"^[A-Z0-9-]+$").WithMessage("Serial number can only contain uppercase letters, numbers and hyphens");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid machine status");

        RuleFor(x => x.Material)
            .IsInEnum().WithMessage("Invalid material type");

        RuleFor(x => x.StorekeeperId)
            .GreaterThan(0).WithMessage("Storekeeper ID must be greater than 0");

        RuleFor(x => x.Productions)
            .Must(x => x.All(y => new MachineProductionValidator().Validate(y).IsValid)).WithMessage("MachineProduction is not valid");
    }
}
