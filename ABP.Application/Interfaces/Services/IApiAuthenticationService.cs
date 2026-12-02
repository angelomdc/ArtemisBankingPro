using ABP.Application.DTOs.Account;

namespace ABP.Application.Interfaces.Services;

public interface IApiAuthenticationService
{
    Task<AuthenticationResponse> LoginAsync(
        string userName,
        string password);
}
