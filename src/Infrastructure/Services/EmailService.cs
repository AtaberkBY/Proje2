using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public sealed class EmailService(ILogger<EmailService> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        // logger.LogInformation("Email gönderildi -> Alıcı: {To}, Konu: {Subject}", to, subject);
        // return Task.CompletedTask;
        throw new NotImplementedException();
    }
}
