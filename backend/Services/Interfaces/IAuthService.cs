using ProLink.Application.DTOs.Auth;

namespace ProLink.Application.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<LoginResponse> LoginAsync(LoginRequest request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<LoginResponse> GoogleLoginAsync(GoogleLoginRequest request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<LoginResponse> VerifyOtpAsync(VerifyOtpRequest request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task LogoutAsync(string userId, string refreshToken, CancellationToken cancellationToken = default);
    Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
    Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default);
    Task<TwoFactorSetupResponse> SetupTwoFactorAsync(string userId, CancellationToken cancellationToken = default);
    Task EnableTwoFactorAsync(string userId, TwoFactorRequest request, CancellationToken cancellationToken = default);
    Task DisableTwoFactorAsync(string userId, TwoFactorRequest request, CancellationToken cancellationToken = default);
    Task ResendVerificationEmailAsync(ResendVerificationRequest request, CancellationToken cancellationToken = default);
    Task ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
}
