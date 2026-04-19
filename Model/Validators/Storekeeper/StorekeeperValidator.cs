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
            .Matches(@"^[А-Яа-я\s-]+$").WithMessage("FIO can only contain Russian letters, spaces and hyphens");

        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Login is required")
            .MinimumLength(3).WithMessage("Login must be at least 3 characters")
            .MaximumLength(50).WithMessage("Login must not exceed 50 characters")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Login can only contain English letters, numbers and underscores");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 6 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.IsDelete)
            .NotNull().WithMessage("IsDelete flag is required");
    }
}
