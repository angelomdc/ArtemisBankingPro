using ABP.Application.DTOs;
using ABP.Application.DTOs.Users;

namespace ABP.Application.Interfaces.Services;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        string? role = null,
        bool commerceOnly = false);

    Task<UserDto?> GetByIdAsync(string id);

    Task<UserDetailDto?> GetDetailAsync(string id);

    Task<CreateUserResult> CreateAsync(
        CreateUserDto model,
        string performedByUserId,
        string baseUrl);

    Task<string?> UpdateAsync(
        EditUserDto model,
        string performedByUserId,
        bool allowCommerce = false);

    Task<string?> ChangeStatusAsync(
        string id,
        bool isActive,
        string performedByUserId,
        bool allowCommerce = false);
}
