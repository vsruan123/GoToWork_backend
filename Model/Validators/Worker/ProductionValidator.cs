using FluentValidation;
using Model.Models.Worker;

namespace Model.Validators.Worker;

public class ProductionValidator : AbstractValidator<Production>
{
    public ProductionValidator()
    {
        RuleFor(x => x.ProductionNumber)
            .NotEmpty().WithMessage("Production number is required")
            .MaximumLength(10).WithMessage("Production number must not exceed 10 characters")
            .Matches(@"^[A-Z0-9-]+$").WithMessage("Production number can only contain uppercase letters, numbers and hyphens");

        RuleFor(x => x.DateStart)
            .NotEmpty().WithMessage("Start date is required");

        RuleFor(x => x.DateEnd)
            .GreaterThan(x => x.DateStart)
            .When(x => x.DateEnd.HasValue)
            .WithMessage("End date must be greater than start date");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("Worker ID must be greater than 0");
    }
}
