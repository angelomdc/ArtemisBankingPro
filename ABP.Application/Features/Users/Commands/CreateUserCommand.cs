using ABP.Application.DTOs.Users;
using ABP.Application.Exceptions;
using ABP.Application.Interfaces.Services;
using MediatR;

namespace ABP.Application.Features.Users.Commands;

public record CreateUserCommand(
    CreateUserDto Model,
    string PerformedByUserId)
    : IRequest<CreateUserResult>;

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, CreateUserResult>
{
    private readonly IUserService _users;

    public CreateUserCommandHandler(IUserService users)
    {
        _users = users;
    }

    public async Task<CreateUserResult> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _users.CreateAsync(
            request.Model,
            request.PerformedByUserId,
            string.Empty);

        if (!result.Succeeded)
        {
            var error = result.Error ??
                "No fue posible crear el usuario.";

            if (result.StatusCode == 409)
                throw new ConflictException(error);

            if (result.StatusCode == 404)
                throw new KeyNotFoundException(error);

            throw new BadRequestException(error);
        }

        return result;
    }
}
