using Notification.Application.DTOs;
using Notification.Application.Interfaces;
using Serilog;

namespace Notification.Infrastructure.Services;

public sealed class ConsoleNotificationDispatcher : INotificationDispatcher
{
    public Task<NotificationDto> DispatchAsync(NotificationDto dto, CancellationToken cancellationToken = default)
    {
        Log.Information("Sending {Channel} notification to {Recipient}: {Content}", dto.Channel, dto.Recipient, dto.Content);
        return Task.FromResult(dto);
    }
}
