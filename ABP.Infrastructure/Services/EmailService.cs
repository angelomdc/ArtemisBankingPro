using System.Net;
using System.Net.Mail;
using ABP.Application.Interfaces.Services;
using ABP.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace ABP.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(
                _settings.SenderEmail,
                _settings.SenderName),

            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(to);

        using var client = new SmtpClient(
            _settings.Host,
            _settings.Port);

        client.EnableSsl = _settings.EnableSsl;
        client.UseDefaultCredentials = false;

        if (!string.IsNullOrWhiteSpace(_settings.Username))
        {
            client.Credentials = new NetworkCredential(
                _settings.Username,
                _settings.Password);
        }

        await client.SendMailAsync(
            message, cancellationToken);
    }
}
