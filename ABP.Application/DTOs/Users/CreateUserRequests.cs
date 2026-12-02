namespace ABP.Application.DTOs.Users;

public class CreateCommerceUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Identification { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public decimal? InitialAmount { get; set; }
}

public class CreateUserRequest : CreateCommerceUserRequest
{
    public string Role { get; set; } = string.Empty;
}
