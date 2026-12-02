using FluentValidation;

namespace ABP.Application.Features.Account.Commands;

public class ConfirmAccountCommandValidator
    : AbstractValidator<ConfirmAccountCommand>
{
    public ConfirmAccountCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .Length(64)
            .Matches("^[a-fA-F0-9]+$")
            .WithMessage("El token no es valido.");
    }
}

public class GetResetTokenCommandValidator
    : AbstractValidator<GetResetTokenCommand>
{
    public GetResetTokenCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .MaximumLength(256)
            .WithMessage("El nombre de usuario es requerido.");
    }
}

public class ResetPasswordCommandValidator
    : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .MaximumLength(450);

        RuleFor(x => x.Token)
            .NotEmpty()
            .Length(64)
            .Matches("^[a-fA-F0-9]+$");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(1024);

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .Equal(x => x.Password)
            .WithMessage("Las contrasenas deben coincidir.");
    }
}
