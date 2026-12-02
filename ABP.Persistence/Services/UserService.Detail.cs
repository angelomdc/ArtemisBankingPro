using ABP.Application.DTOs.Users;
using ABP.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ABP.Persistence.Services;

public partial class UserService
{
    public async Task<UserDetailDto?> GetDetailAsync(string id)
    {
        var user = await GetByIdAsync(id);

        if (user == null)
            return null;

        var account = await _context.SavingsAccounts
            .AsNoTracking()
            .SingleOrDefaultAsync(x =>
                x.UserId == id &&
                x.Type == AccountType.Principal);

        return new UserDetailDto
        {
            Id = user.Id,
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Identification = user.Identification,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            CommerceId = user.CommerceId,
            CommerceName = user.CommerceName,

            MainAccount = account == null
                ? null
                : new MainAccountDto
                {
                    AccountNumber = account.AccountNumber,
                    Balance = account.Balance,
                    IsPrincipal = true,

                    Status = account.Status == ProductStatus.Active
                        ? "Activa"
                        : "Cancelada"
                }
        };
    }
}
