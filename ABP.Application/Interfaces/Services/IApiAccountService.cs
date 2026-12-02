namespace ABP.Application.Interfaces.Services;

public interface IApiAccountService
{
    Task ConfirmAsync(string token);

    Task RequestResetTokenAsync(string userName);

    Task ResetPasswordAsync(
        string userId,
        string token,
        string password);
}
