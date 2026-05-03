using FluentValidation;
using Model.Models.Storekeeper;

namespace Model.Validators.Storekeeper;

public class ProductValidator : AbstractValidator<Product>
{
    public ProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.ProductNumber)
            .NotEmpty().WithMessage("Product number is required")
            .MaximumLength(50).WithMessage("Product number must not exceed 50 characters")
            .Matches(@"^[A-Z0-9-]+$").WithMessage("Product number can only contain uppercase letters, numbers and hyphens");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

        RuleFor(x => x.StorekeeperId)
            .GreaterThan(0).WithMessage("Storekeeper ID must be greater than 0");

        RuleFor(x => x.Machines)
            .Must(x => x.All(y => new ProductMachineValidator().Validate(y).IsValid)).WithMessage("ProductMachine is not valid");
    }
}
