using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProLink.Application.Services.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace ProLink.Infrastructure.External.EmailProvider;

public class SendGridEmailService : IEmailService
{
    private readonly ISendGridClient _client;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly ILogger<SendGridEmailService> _logger;
    private readonly bool _bypassEmail;

    public SendGridEmailService(
        ISendGridClient client,
        IConfiguration configuration,
        ILogger<SendGridEmailService> logger)
    {
        _client = client;
        _logger = logger;
        _fromEmail = configuration["SendGrid:FromEmail"] ?? "noreply@prolink.com";
        _fromName = configuration["SendGrid:FromName"] ?? "ProLink";
        
        var apiKey = configuration["SendGrid:ApiKey"];
        _bypassEmail = string.IsNullOrEmpty(apiKey) || apiKey.StartsWith("SG.placeholder");
    }

    public async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (_bypassEmail)
        {
            _logger.LogInformation("[LOCAL EMAIL DEV SINK] Bypassing SendGrid dispatch. To: {To}, Subject: {Subject}, Body: {Body}", to, subject, body);
            return;
        }

        var message = MailHelper.CreateSingleEmail(
            new EmailAddress(_fromEmail, _fromName),
            new EmailAddress(to),
            subject,
            plainTextContent: body,
            htmlContent: body);

        var response = await _client.SendEmailAsync(message, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Body.ReadAsStringAsync(cancellationToken);
            _logger.LogError("SendGrid email failed with status {StatusCode}: {Body}", response.StatusCode, responseBody);
            throw new InvalidOperationException($"Failed to send email. Status: {response.StatusCode}");
        }
    }

    public Task SendVerificationEmailAsync(string to, string token, CancellationToken cancellationToken = default) =>
        SendEmailAsync(to, "Verify your ProLink email", $"Your verification token: {token}", cancellationToken);

    public Task SendPasswordResetEmailAsync(string to, string token, CancellationToken cancellationToken = default) =>
        SendEmailAsync(to, "Reset your ProLink password", $"Your password reset token: {token}", cancellationToken);
}
