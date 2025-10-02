namespace Notification.Application.DTOs;

public record NotificationDto(Guid Id, string Recipient, string Channel, string Content, DateTime CreatedOn);
