using ProLink.Domain.Entities;

namespace ProLink.Application.Services.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles);
    string GenerateRefreshToken();
    string GenerateEmailVerificationToken(string userId, string email);
    string GeneratePasswordResetToken(string userId, string email);
    (string? UserId, string? Email) ValidatePurposeToken(string token, string purpose);
}
