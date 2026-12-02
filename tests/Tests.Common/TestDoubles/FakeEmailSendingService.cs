using System.Collections.Concurrent;
using Application.Common.Interfaces;

namespace Tests.Common.TestDoubles;

public sealed class FakeEmailSendingService : IEmailSendingService
{
    private readonly ConcurrentQueue<SentEmailMessage> _messages = new();

    public IReadOnlyCollection<SentEmailMessage> Messages => [.. _messages];

    public Task SendEmailAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        _messages.Enqueue(new SentEmailMessage(recipient, subject, body));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        while (_messages.TryDequeue(out _))
        {
        }
    }
}
