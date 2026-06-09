using Microsoft.Extensions.Logging;
using ProLink.Application.Services.Interfaces;

namespace ProLink.Application.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Email stub: To={To}, Subject={Subject}", to, subject);
        return Task.CompletedTask;
    }

    public Task SendVerificationEmailAsync(string to, string token, CancellationToken cancellationToken = default) =>
        SendEmailAsync(to, "Verify your LinkedIn email", $"Verification token: {token}", cancellationToken);

    public Task SendPasswordResetEmailAsync(string to, string token, CancellationToken cancellationToken = default) =>
        SendEmailAsync(to, "Reset your LinkedIn password", $"Reset token: {token}", cancellationToken);
}
