using FluentValidation;
using Model.Models.Storekeeper;
namespace Model.Validators.Storekeeper;

public class ProductMachineValidator : AbstractValidator<ProductMachine>
{
    public ProductMachineValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be greater than 0");

        RuleFor(x => x.MachineId)
            .GreaterThan(0).WithMessage("Machine ID must be greater than 0");
    }
}
