using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Auth;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Services.Interfaces;

namespace ProLink.API.Controllers;

public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);
        return OkResponse(result, "Registration successful.");
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, UserIpAddress, cancellationToken);
        return OkResponse(result, "Login successful.");
    }

    [HttpPost("google-login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> GoogleLogin([FromBody] GoogleLoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.GoogleLoginAsync(request, UserIpAddress, cancellationToken);
        return OkResponse(result, "Google login successful.");
    }

    [HttpPost("verify-otp")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.VerifyOtpAsync(request, UserIpAddress, cancellationToken);
        return OkResponse(result, "OTP verification successful.");
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.RefreshTokenAsync(request, UserIpAddress, cancellationToken);
        return OkResponse(result, "Token refreshed successfully.");
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        await _authService.LogoutAsync(UserId, request.RefreshToken, cancellationToken);
        return OkResponse<object>(null, "Logout successful.");
    }

    [HttpPost("forgot-password")]
    public async Task<ActionResult<ApiResponse<object>>> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        await _authService.ForgotPasswordAsync(request, cancellationToken);
        return OkResponse<object>(null, "Password reset email sent if account exists.");
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        await _authService.ResetPasswordAsync(request, cancellationToken);
        return OkResponse<object>(null, "Password reset successful.");
    }

    [HttpPost("verify-email")]
    public async Task<ActionResult<ApiResponse<object>>> VerifyEmail([FromBody] VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        await _authService.VerifyEmailAsync(request, cancellationToken);
        return OkResponse<object>(null, "Email verified successfully.");
    }

    [Authorize]
    [HttpPost("2fa/setup")]
    public async Task<ActionResult<ApiResponse<TwoFactorSetupResponse>>> Setup2FA(CancellationToken cancellationToken)
    {
        var result = await _authService.SetupTwoFactorAsync(UserId, cancellationToken);
        return OkResponse(result, "2FA setup secret generated.");
    }

    [Authorize]
    [HttpPost("2fa/enable")]
    public async Task<ActionResult<ApiResponse<object>>> Enable2FA([FromBody] TwoFactorRequest request, CancellationToken cancellationToken)
    {
        await _authService.EnableTwoFactorAsync(UserId, request, cancellationToken);
        return OkResponse<object>(null, "2FA enabled successfully.");
    }

    [Authorize]
    [HttpPost("2fa/disable")]
    public async Task<ActionResult<ApiResponse<object>>> Disable2FA([FromBody] TwoFactorRequest request, CancellationToken cancellationToken)
    {
        await _authService.DisableTwoFactorAsync(UserId, request, cancellationToken);
        return OkResponse<object>(null, "2FA disabled successfully.");
    }

    [HttpPost("resend-verification")]
    public async Task<ActionResult<ApiResponse<object>>> ResendVerification([FromBody] ResendVerificationRequest request, CancellationToken cancellationToken)
    {
        await _authService.ResendVerificationEmailAsync(request, cancellationToken);
        return OkResponse<object>(null, "Verification email resent.");
    }

    [Authorize]
    [HttpPut("change-password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await _authService.ChangePasswordAsync(UserId, request, cancellationToken);
        return OkResponse<object>(null, "Password changed successfully.");
    }
}
