using ABP.Application.Interfaces.Services;
using MediatR;

namespace ABP.Application.Features.Account.Commands;

public record ConfirmAccountCommand(string Token)
    : IRequest;

public record GetResetTokenCommand(string UserName)
    : IRequest;

public record ResetPasswordCommand(
    string UserId,
    string Token,
    string Password,
    string ConfirmPassword)
    : IRequest;

public class ConfirmAccountCommandHandler
    : IRequestHandler<ConfirmAccountCommand>
{
    private readonly IApiAccountService _service;

    public ConfirmAccountCommandHandler(
        IApiAccountService service)
    {
        _service = service;
    }

    public async Task Handle(
        ConfirmAccountCommand request,
        CancellationToken cancellationToken)
    {
        await _service.ConfirmAsync(request.Token);
    }
}

public class GetResetTokenCommandHandler
    : IRequestHandler<GetResetTokenCommand>
{
    private readonly IApiAccountService _service;

    public GetResetTokenCommandHandler(
        IApiAccountService service)
    {
        _service = service;
    }

    public async Task Handle(
        GetResetTokenCommand request,
        CancellationToken cancellationToken)
    {
        await _service.RequestResetTokenAsync(
            request.UserName);
    }
}

public class ResetPasswordCommandHandler
    : IRequestHandler<ResetPasswordCommand>
{
    private readonly IApiAccountService _service;

    public ResetPasswordCommandHandler(
        IApiAccountService service)
    {
        _service = service;
    }

    public async Task Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        await _service.ResetPasswordAsync(
            request.UserId,
            request.Token,
            request.Password);
    }
}
