using FluentValidation;
using Model.Models.Worker;

namespace Model.Validators.Worker;

public class ProductionProductValidator : AbstractValidator<ProductionProduct>
{
    public ProductionProductValidator()
    {
        RuleFor(x => x.ProductionId)
            .GreaterThan(0).WithMessage("Production ID must be greater than 0");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be greater than 0");
    }
}
