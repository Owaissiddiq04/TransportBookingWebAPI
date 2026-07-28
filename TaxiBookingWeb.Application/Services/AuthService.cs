using Microsoft.Extensions.Configuration;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Entities;

namespace TaxiBookingWeb.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly int _refreshTokenDays;

    public AuthService(IUnitOfWork uow, IPasswordHasher hasher, IJwtTokenService jwt, IConfiguration config)
    {
        _uow = uow;
        _hasher = hasher;
        _jwt = jwt;
        _refreshTokenDays = int.TryParse(config["Jwt:RefreshTokenDays"], out var d) ? d : 7;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var exists = await _uow.Users.ExistsAsync(u => u.MobileNumber == dto.MobileNumber);
        if (exists)
            throw new ConflictException("Mobile number is already registered.");

        var userRole = (await _uow.Roles.GetAllAsync()).FirstOrDefault(r => r.Name == "User")
            ?? throw new NotFoundException("Default 'User' role not configured.");

        var user = new User
        {
            FullName = dto.FullName,
            MobileNumber = dto.MobileNumber,
            PasswordHash = _hasher.Hash(dto.Password),
            RoleId = userRole.Id,
            IsActive = true
        };

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();

        user.Role = userRole;
        return await BuildAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = _uow.Users.Query().FirstOrDefault(u => u.MobileNumber == dto.MobileNumber);
        if (user == null || !_hasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAppException("Invalid mobile number or password.");

        if (!user.IsActive)
            throw new UnauthorizedAppException("This account has been deactivated.");

        user.Role ??= (await _uow.Roles.GetByIdAsync(user.RoleId))!;
        return await BuildAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var existing = _uow.RefreshTokens.Query().FirstOrDefault(rt => rt.Token == refreshToken);
        if (existing == null || !existing.IsActive)
            throw new UnauthorizedAppException("Invalid or expired refresh token.");

        var user = await _uow.Users.GetByIdAsync(existing.UserId)
            ?? throw new NotFoundException("User not found.");
        user.Role ??= (await _uow.Roles.GetByIdAsync(user.RoleId))!;

        // Rotate: revoke old, issue new
        existing.RevokedAt = DateTime.UtcNow;
        var newRefreshToken = _jwt.GenerateRefreshToken();
        existing.ReplacedByToken = newRefreshToken;
        _uow.RefreshTokens.Update(existing);

        await _uow.RefreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenDays)
        });

        await _uow.SaveChangesAsync();

        var (accessToken, expiresAt) = _jwt.GenerateAccessToken(user);
        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            AccessTokenExpiresAt = expiresAt,
            User = MapUser(user)
        };
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken)
    {
        var existing = _uow.RefreshTokens.Query().FirstOrDefault(rt => rt.Token == refreshToken);
        if (existing == null) return;

        existing.RevokedAt = DateTime.UtcNow;
        _uow.RefreshTokens.Update(existing);
        await _uow.SaveChangesAsync();
    }

    private async Task<AuthResponseDto> BuildAuthResponseAsync(User user)
    {
        var (accessToken, expiresAt) = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken();

        await _uow.RefreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenDays)
        });
        await _uow.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = expiresAt,
            User = MapUser(user)
        };
    }

    private static UserDto MapUser(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        MobileNumber = user.MobileNumber,
        Role = user.Role?.Name ?? string.Empty,
        IsActive = user.IsActive
    };
}
