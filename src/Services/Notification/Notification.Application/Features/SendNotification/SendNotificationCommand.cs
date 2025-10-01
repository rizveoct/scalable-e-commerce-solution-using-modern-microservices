using Notification.Application.DTOs;
using Notification.Application.Interfaces;

namespace Notification.Application.Features.SendNotification;

public sealed class SendNotificationCommand
{
    public string Recipient { get; init; } = default!;
    public string Channel { get; init; } = default!;
    public string Content { get; init; } = default!;
}

public sealed class SendNotificationCommandHandler
{
    private readonly INotificationDispatcher _dispatcher;

    public SendNotificationCommandHandler(INotificationDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public Task<NotificationDto> HandleAsync(SendNotificationCommand command, CancellationToken cancellationToken)
    {
        var dto = new NotificationDto(Guid.NewGuid(), command.Recipient, command.Channel, command.Content, DateTime.UtcNow);
        return _dispatcher.DispatchAsync(dto, cancellationToken);
    }
}
