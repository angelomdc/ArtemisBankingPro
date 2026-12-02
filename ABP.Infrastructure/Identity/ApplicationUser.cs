using Microsoft.AspNetCore.Identity;

namespace ABP.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public bool IsPasswordRecoveryPending { get; set; } = false;

    public bool IsAdministrativelyDisabled { get; set; } = false;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Identification { get; set; }
    public bool IsActive { get; set; } = false;
    public int? CommerceId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}

