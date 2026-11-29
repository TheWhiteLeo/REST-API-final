namespace Application.Common.Interfaces;

public interface IEmailSendingService
{
    Task SendEmailAsync(string recipient, string subject, string body, CancellationToken cancellationToken);
}
