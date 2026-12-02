using FluentValidation;

namespace ABP.Application.Features.Users.Queries;

public class GetUsersQueryValidator
    : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("La pagina debe ser mayor que cero.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 20)
            .WithMessage("PageSize debe estar entre 1 y 20.");

        RuleFor(x => x.Role)
            .Must(role =>
                role == null ||
                new[] { "administrador", "cajero", "cliente" }
                    .Contains(role.Trim().ToLowerInvariant()))
            .WithMessage("El rol indicado no es valido.");
    }
}

public class GetCommerceUsersQueryValidator
    : AbstractValidator<GetCommerceUsersQuery>
{
    public GetCommerceUsersQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 20);
    }
}

public class GetUserDetailQueryValidator
    : AbstractValidator<GetUserDetailQuery>
{
    public GetUserDetailQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .MaximumLength(450);
    }
}
