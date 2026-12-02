namespace ABP.Application.DTOs.Users;

public class UserDetailDto : UserDto
{
    public MainAccountDto? MainAccount { get; set; }
}

public class MainAccountDto
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public bool IsPrincipal { get; set; }
    public string Status { get; set; } = string.Empty;
}
