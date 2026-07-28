using TaxiBookingWeb.Domain.Entities;

namespace TaxiBookingWeb.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface IJwtTokenService
{
    (string token, DateTime expiresAt) GenerateAccessToken(User user);
    string GenerateRefreshToken();
}

/// <summary>
/// Resolves the authenticated user's identity from the current HTTP context.
/// Implemented in the API layer (reads JWT claims) and consumed by Application services.
/// </summary>
public interface ICurrentUserService
{
    int UserId { get; }
    string Role { get; }
    bool IsAdmin { get; }
}
