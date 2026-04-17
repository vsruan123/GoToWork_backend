using FluentValidation;
using Model.Models.Storekeeper;

namespace Model.Validators.Storekeeper;

public class MachineProductionValidator : AbstractValidator<MachineProduction>
{
    public MachineProductionValidator()
    {
        RuleFor(x => x.MachineId)
            .GreaterThan(0).WithMessage("Machine ID must be greater than 0");

        RuleFor(x => x.ProductionId)
            .GreaterThan(0).WithMessage("Production ID must be greater than 0");
    }
}
