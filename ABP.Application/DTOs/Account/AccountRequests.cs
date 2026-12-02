namespace ABP.Application.DTOs.Account;

public class ConfirmAccountRequest
{
    public string Token { get; set; } = string.Empty;
}

public class GetResetTokenRequest
{
    public string UserName { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
