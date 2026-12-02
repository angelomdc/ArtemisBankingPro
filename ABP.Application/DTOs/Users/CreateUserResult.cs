namespace ABP.Application.DTOs.Users;

public class CreateUserResult
{
    public bool Succeeded { get; set; }
    public string? UserId { get; set; }
    public string? Error { get; set; }
    public string? Warning { get; set; }
    public int StatusCode { get; set; } = 400;
}
