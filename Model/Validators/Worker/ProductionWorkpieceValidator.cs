using FluentValidation;
using Model.Models.Worker;

namespace Model.Validators.Worker;

public class ProductionWorkpieceValidator : AbstractValidator<ProductionWorkpiece>
{
    public ProductionWorkpieceValidator()
    {
        RuleFor(x => x.ProductionId)
            .GreaterThan(0).WithMessage("Production ID must be greater than 0");

        RuleFor(x => x.WorkpieceId)
            .GreaterThan(0).WithMessage("Workpiece ID must be greater than 0");

        RuleFor(x => x.Count)
            .GreaterThan(0).WithMessage("Count must be greater than 0")
            .LessThanOrEqualTo(1000000).WithMessage("Count must not exceed 1,000,000");
    }
}
