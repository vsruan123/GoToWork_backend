using FluentValidation;
using Model.Models.Storekeeper;

namespace Model.Validators.Storekeeper;

public class RequirementValidator : AbstractValidator<Requirement>
{
    public RequirementValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

        RuleFor(x => x.TypeExecution)
            .IsInEnum().WithMessage("Invalid execution type");

        RuleFor(x => x.StorekeeperId)
            .GreaterThan(0).WithMessage("Storekeeper ID must be greater than 0");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be greater than 0");
    }
}
