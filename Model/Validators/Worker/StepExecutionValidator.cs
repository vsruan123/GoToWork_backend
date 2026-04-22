using FluentValidation;
using Model.Models.Worker;

namespace Model.Validators.Worker;

public class StepExecutionValidator : AbstractValidator<StepExecution>
{
    public StepExecutionValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required");

        RuleFor(x => x.DateStart)
            .NotEmpty().WithMessage("Start date is required");

        RuleFor(x => x.DateEnd)
            .GreaterThan(x => x.DateStart)
            .When(x => x.DateEnd.HasValue)
            .WithMessage("End date must be greater than start date");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("Worker ID must be greater than 0");

        RuleFor(x => x.ProductionId)
            .GreaterThan(0).WithMessage("Production ID must be greater than 0");
    }
}
