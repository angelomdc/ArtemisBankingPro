using ABP.Application.DTOs;
using ABP.Application.DTOs.Users;
using ABP.Application.Interfaces.Services;
using ABP.Infrastructure.Identity;
using ABP.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ABP.Persistence.Services;

public partial class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    private readonly Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> _userManager;
    private readonly ABP.Application.Interfaces.Repositories.IUnitOfWork _unitOfWork;
    private readonly IAccountActivationService _activation;
    private readonly Microsoft.Extensions.Logging.ILogger<UserService> _logger;

    public UserService(
        ApplicationDbContext context,
        Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager,
        ABP.Application.Interfaces.Repositories.IUnitOfWork unitOfWork,
        IAccountActivationService activation,
        Microsoft.Extensions.Logging.ILogger<UserService> logger)
    {
        _context = context;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _activation = activation;
        _logger = logger;
    }

    private IQueryable<UserDto> BuildQuery()
    {
        return
            from user in _context.Users.AsNoTracking()
            join userRole in _context.UserRoles
                on user.Id equals userRole.UserId
            join role in _context.Roles
                on userRole.RoleId equals role.Id

            select new UserDto
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName,
                Identification = user.Identification ?? "",
                Email = user.Email ?? "",
                Role = role.Name ?? "",
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                CommerceId = user.CommerceId,
                CommerceName = _context.Commerces
                    .Where(c => c.Id == user.CommerceId)
                    .Select(c => c.Name)
                    .FirstOrDefault()
            };
    }

    public async Task<PagedResult<UserDto>> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        string? role = null,
        bool commerceOnly = false)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 20);

        var query = BuildQuery();

        if (commerceOnly)
        {
            query = query.Where(x => x.Role == "Comercio");
        }
        else
        {
            query = query.Where(x =>
                x.Role == "Administrador" ||
                x.Role == "Cajero" ||
                x.Role == "Cliente");

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(x => x.Role == role);
            }
        }

        var totalRecords = await query.CountAsync();

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling((double)totalRecords / pageSize));

        page = Math.Min(page, totalPages);

        var users = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<UserDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            Data = users
        };
    }

    public async Task<UserDto?> GetByIdAsync(string id)
    {
        return await BuildQuery()
            .SingleOrDefaultAsync(x => x.Id == id);
    }
}


