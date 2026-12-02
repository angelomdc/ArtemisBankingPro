using ABP.Application.DTOs.Account;

namespace ABP.Application.Interfaces.Services;

public interface IJwtService
{
    AuthenticationResponse GenerateToken(
        string userId,
        string userName,
        string email,
        string role,
        string securityStamp,
        int? commerceId);
}
