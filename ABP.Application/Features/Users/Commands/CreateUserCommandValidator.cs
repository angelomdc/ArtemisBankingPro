using FluentValidation;

namespace ABP.Application.Features.Users.Commands;

public class CreateUserCommandValidator
    : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Model.FirstName)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.Model.LastName)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.Model.Identification)
            .NotEmpty().MaximumLength(20);

        RuleFor(x => x.Model.Email)
            .NotEmpty().EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Model.UserName)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.Model.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(1024);

        RuleFor(x => x.Model.ConfirmPassword)
            .NotEmpty()
            .Equal(x => x.Model.Password)
            .WithMessage("Las contrasenas deben coincidir.");

        RuleFor(x => x.Model.Role)
            .Must(role => new[]
            {
                "Administrador", "Cajero", "Cliente", "Comercio"
            }.Contains(role));

        RuleFor(x => x.Model.InitialBalance)
            .InclusiveBetween(0, 9999999999999999.99m)
            .Must(amount => decimal.Round(amount, 2) == amount);

        RuleFor(x => x.Model.CommerceId)
            .Must(id => id.HasValue && id.Value > 0)
            .When(x => x.Model.Role == "Comercio");

        RuleFor(x => x.PerformedByUserId)
            .NotEmpty();
    }
}
