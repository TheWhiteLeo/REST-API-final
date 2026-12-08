using Application.Common.Interfaces;

namespace Infrastructure.Services;

public class EmailSendingService : IEmailSendingService
{
    public Task SendEmailAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken)
        => Task.CompletedTask;
}
