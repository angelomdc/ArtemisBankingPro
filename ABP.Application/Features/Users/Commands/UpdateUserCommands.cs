using ABP.Application.DTOs.Users;
using ABP.Application.Exceptions;
using ABP.Application.Interfaces.Services;
using MediatR;

namespace ABP.Application.Features.Users.Commands;

public record UpdateUserCommand(
    EditUserDto Model,
    string PerformedByUserId)
    : IRequest;

public record ChangeUserStatusCommand(
    string Id,
    bool? Status,
    string PerformedByUserId)
    : IRequest;

public class UpdateUserCommandHandler
    : IRequestHandler<UpdateUserCommand>
{
    private readonly IUserService _users;

    public UpdateUserCommandHandler(IUserService users)
    {
        _users = users;
    }

    public async Task Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(
            request.Model.Id);

        if (user == null)
            throw new KeyNotFoundException(
                "El usuario indicado no existe.");

        if (request.Model.Id == request.PerformedByUserId)
            throw new ForbiddenException(
                "No puede editar su propia cuenta.");

        var error = await _users.UpdateAsync(
            request.Model,
            request.PerformedByUserId,
            allowCommerce: true);

        if (error == null)
            return;

        if (error.StartsWith("Ya existe otro usuario",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException(error);
        }

        throw new BadRequestException(error);
    }
}

public class ChangeUserStatusCommandHandler
    : IRequestHandler<ChangeUserStatusCommand>
{
    private readonly IUserService _users;

    public ChangeUserStatusCommandHandler(
        IUserService users)
    {
        _users = users;
    }

    public async Task Handle(
        ChangeUserStatusCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Id == request.PerformedByUserId)
            throw new ForbiddenException(
                "No puede modificar su propio estado.");

        var user = await _users.GetByIdAsync(request.Id);

        if (user == null)
            throw new KeyNotFoundException(
                "El usuario indicado no existe.");

        if (!request.Status.HasValue)
            throw new BadRequestException(
                "El campo status es requerido.");

        var error = await _users.ChangeStatusAsync(
            request.Id,
            request.Status.Value,
            request.PerformedByUserId,
            allowCommerce: true);

        if (error != null)
            throw new BadRequestException(error);
    }
}
