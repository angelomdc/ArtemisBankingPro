using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ABP.Application.DTOs.Account;
using ABP.Application.Interfaces.Services;
using ABP.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ABP.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;

    public JwtService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public AuthenticationResponse GenerateToken(
        string userId,
        string userName,
        string email,
        string role,
        string securityStamp,
        int? commerceId)
    {
        if (role != "Administrador" && role != "Comercio")
            throw new InvalidOperationException(
                "Role not permitted.");

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new Claim(
                JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),

            new Claim("name", userName),
            new Claim("email", email),
            new Claim("role", role),
            new Claim("security_stamp", securityStamp)
        };

        if (role == "Comercio" && commerceId.HasValue)
        {
            claims.Add(new Claim(
                "commerceId",
                commerceId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(_settings.Key));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var expiration = DateTime.UtcNow.AddMinutes(
            _settings.DurationInMinutes);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiration,
            signingCredentials: credentials);

        return new AuthenticationResponse
        {
            Id = userId,
            UserName = userName,
            Email = email,
            Role = role,
            CommerceId = commerceId,
            ExpiresAt = expiration,
            Token = new JwtSecurityTokenHandler()
                .WriteToken(token)
        };
    }
}

