using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProLink.Application.Services.Interfaces;

namespace ProLink.Infrastructure.External.EmailProvider;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;
    private readonly string _host;
    private readonly int _port;
    private readonly bool _enableSsl;
    private readonly string _username;
    private readonly string _password;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly bool _bypassEmail;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        _host = configuration["Smtp:Host"] ?? "smtp.gmail.com";
        _port = int.TryParse(configuration["Smtp:Port"], out var port) ? port : 587;
        _enableSsl = !bool.TryParse(configuration["Smtp:EnableSsl"], out var ssl) || ssl;
        _username = configuration["Smtp:Username"] ?? "";
        _password = configuration["Smtp:Password"] ?? "";
        _fromEmail = configuration["Smtp:FromEmail"] ?? "noreply@linkedin.com";
        _fromName = configuration["Smtp:FromName"] ?? "LinkedIn";

        _bypassEmail = string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password);
    }

    public async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (_bypassEmail)
        {
            _logger.LogInformation("[LOCAL SMTP DEV SINK] Bypassing SMTP dispatch (credentials missing). To: {To}, Subject: {Subject}, Body: {Body}", to, subject, body);
            return;
        }

        using var client = new SmtpClient(_host, _port)
        {
            Credentials = new NetworkCredential(_username, _password),
            EnableSsl = _enableSsl
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_fromEmail, _fromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mailMessage.To.Add(to);

        _logger.LogInformation("Sending SMTP email to {To} with subject {Subject}...", to, subject);
        await client.SendMailAsync(mailMessage);
    }

    public Task SendVerificationEmailAsync(string to, string token, CancellationToken cancellationToken = default) =>
        SendEmailAsync(to, "Verify your LinkedIn email", $"Your verification token: {token}", cancellationToken);

    public Task SendPasswordResetEmailAsync(string to, string token, CancellationToken cancellationToken = default) =>
        SendEmailAsync(to, "Reset your LinkedIn password", $"Your password reset token: {token}", cancellationToken);
}
