namespace ABP.Application.Interfaces.Services;

public interface IPasswordRecoveryService
{
    Task<string?> RequestAsync(
        string username,
        string baseUrl);

    Task<string?> ValidateAsync(string token);

    Task<string?> ResetAsync(
        string token,
        string password);
}
