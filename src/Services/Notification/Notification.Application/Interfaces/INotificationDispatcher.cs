using Notification.Application.DTOs;

namespace Notification.Application.Interfaces;

public interface INotificationDispatcher
{
    Task<NotificationDto> DispatchAsync(NotificationDto dto, CancellationToken cancellationToken = default);
}
