using FluentValidation;
using Model.Models.Worker;

namespace Model.Validators.Worker;

public class WorkpieceValidator : AbstractValidator<Workpiece>
{
    public WorkpieceValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Material)
            .IsInEnum().WithMessage("Invalid material type");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("Worker ID must be greater than 0");
    }
}
