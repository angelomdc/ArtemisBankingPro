using ABP.Application.DTOs.Account;
using ABP.Application.Interfaces.Services;
using MediatR;

namespace ABP.Application.Features.Account.Commands;

public record LoginCommand(
    string UserName,
    string Password)
    : IRequest<AuthenticationResponse>;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, AuthenticationResponse>
{
    private readonly IApiAuthenticationService _authentication;

    public LoginCommandHandler(
        IApiAuthenticationService authentication)
    {
        _authentication = authentication;
    }

    public async Task<AuthenticationResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        return await _authentication.LoginAsync(
            request.UserName,
            request.Password);
    }
}
