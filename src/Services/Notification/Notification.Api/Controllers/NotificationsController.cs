using Microsoft.AspNetCore.Mvc;
using Notification.Application.DTOs;
using Notification.Application.Features.SendNotification;

namespace Notification.Api.Controllers;

[ApiController]
[Route("api/v1/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly SendNotificationCommandHandler _handler;

    public NotificationsController(SendNotificationCommandHandler handler)
    {
        _handler = handler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Send([FromBody] SendNotificationCommand command, CancellationToken cancellationToken)
    {
        var notification = await _handler.HandleAsync(command, cancellationToken);
        return Accepted(notification);
    }
}
