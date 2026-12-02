using ABP.Application.DTOs;
using ABP.Application.DTOs.Users;
using ABP.Application.Interfaces.Services;
using MediatR;

namespace ABP.Application.Features.Users.Queries;

public record GetUsersQuery(
    int Page,
    int PageSize,
    string? Role)
    : IRequest<PagedResult<UserDto>>;

public record GetCommerceUsersQuery(
    int Page,
    int PageSize)
    : IRequest<PagedResult<UserDto>>;

public record GetUserDetailQuery(string Id)
    : IRequest<UserDetailDto>;

public class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, PagedResult<UserDto>>
{
    private readonly IUserService _users;

    public GetUsersQueryHandler(IUserService users)
    {
        _users = users;
    }

    public async Task<PagedResult<UserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var role = request.Role?.Trim().ToLowerInvariant() switch
        {
            "administrador" => "Administrador",
            "cajero" => "Cajero",
            "cliente" => "Cliente",
            _ => null
        };

        return await _users.GetAllAsync(
            request.Page,
            request.PageSize,
            role);
    }
}

public class GetCommerceUsersQueryHandler
    : IRequestHandler<GetCommerceUsersQuery, PagedResult<UserDto>>
{
    private readonly IUserService _users;

    public GetCommerceUsersQueryHandler(IUserService users)
    {
        _users = users;
    }

    public async Task<PagedResult<UserDto>> Handle(
        GetCommerceUsersQuery request,
        CancellationToken cancellationToken)
    {
        return await _users.GetAllAsync(
            request.Page,
            request.PageSize,
            commerceOnly: true);
    }
}

public class GetUserDetailQueryHandler
    : IRequestHandler<GetUserDetailQuery, UserDetailDto>
{
    private readonly IUserService _users;

    public GetUserDetailQueryHandler(IUserService users)
    {
        _users = users;
    }

    public async Task<UserDetailDto> Handle(
        GetUserDetailQuery request,
        CancellationToken cancellationToken)
    {
        return await _users.GetDetailAsync(request.Id)
            ?? throw new KeyNotFoundException(
                "El usuario indicado no existe.");
    }
}
