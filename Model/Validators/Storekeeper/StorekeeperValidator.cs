using FluentValidation;
using StorekeeperModel = Model.Models.Storekeeper.Storekeeper;

namespace Model.Validators.Storekeeper;

public class StorekeeperValidator : AbstractValidator<StorekeeperModel>
{
    public StorekeeperValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.FIO)
            .NotEmpty().WithMessage("FIO is required")
            .MaximumLength(200).WithMessage("FIO must not exceed 200 characters")
            .Matches(@"^[А-Яа-я\s-]+$").WithMessage("FIO can only contain Russian letters, spaces and hyphens");

        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Login is required")
            .MaximumLength(100).WithMessage("Login must not exceed 100 characters")
            .MinimumLength(3).WithMessage("Login must be at least 3 characters")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Login can only contain English letters, numbers and underscores");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MaximumLength(255).WithMessage("Password must not exceed 255 characters")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.IsDelete)
            .NotNull().WithMessage("IsDelete flag is required");
    }
}
