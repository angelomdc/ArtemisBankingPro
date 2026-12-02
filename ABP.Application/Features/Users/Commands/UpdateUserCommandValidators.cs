using FluentValidation;

namespace ABP.Application.Features.Users.Commands;

public class UpdateUserCommandValidator
    : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Model.Id)
            .NotEmpty()
            .MaximumLength(450);

        RuleFor(x => x.Model.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Model.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Model.Identification)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Model.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Model.UserName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Model.Password)
            .MinimumLength(8)
            .MaximumLength(1024)
            .When(x => !string.IsNullOrEmpty(
                x.Model.Password));

        RuleFor(x => x.Model.ConfirmPassword)
            .NotEmpty()
            .Equal(x => x.Model.Password)
            .When(x => !string.IsNullOrEmpty(
                x.Model.Password))
            .WithMessage("Las contrasenas deben coincidir.");

        RuleFor(x => x.Model.AdditionalBalance)
            .InclusiveBetween(0, 9999999999999999.99m)
            .Must(x => decimal.Round(x, 2) == x);

        RuleFor(x => x.PerformedByUserId)
            .NotEmpty();
    }
}

public class ChangeUserStatusCommandValidator
    : AbstractValidator<ChangeUserStatusCommand>
{
    public ChangeUserStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .MaximumLength(450);

        RuleFor(x => x.Status)
            .NotNull()
            .WithMessage("El campo status es requerido.");

        RuleFor(x => x.PerformedByUserId)
            .NotEmpty();
    }
}
