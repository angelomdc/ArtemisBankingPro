namespace ABP.Application.Interfaces.Services;

public interface IAccountActivationService
{
    Task<string> GenerateAsync(string userId);

    Task SendAsync(
        string userId,
        string token,
        string baseUrl, bool sendTokenOnly = false);

    Task<string?> ActivateAsync(string token);
}

