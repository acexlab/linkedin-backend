namespace ProLink.Application.DTOs.Auth;

public class TwoFactorRequest
{
    public string Code { get; set; } = string.Empty;
}

public class TwoFactorSetupResponse
{
    public string Secret { get; set; } = string.Empty;
    public string QrCodeUri { get; set; } = string.Empty;
}
