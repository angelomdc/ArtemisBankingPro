using ABP.Application.DTOs;
using ABP.Application.DTOs.Users;

namespace ABP.Application.ViewModels.Users;

public class UserListViewModel
{
    public string? Role { get; set; }

    public PagedResult<UserDto> Users { get; set; }
        = new();

    public string CurrentUserId { get; set; }
        = string.Empty;
}
