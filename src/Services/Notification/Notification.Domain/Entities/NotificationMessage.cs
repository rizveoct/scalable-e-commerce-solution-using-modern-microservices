namespace Notification.Domain.Entities;

public class NotificationMessage
{
    public Guid Id { get; private set; }
    public string Recipient { get; private set; } = default!;
    public string Channel { get; private set; } = default!;
    public string Content { get; private set; } = default!;
    public DateTime CreatedOn { get; private set; }

    private NotificationMessage()
    {
    }

    public NotificationMessage(string recipient, string channel, string content)
    {
        Id = Guid.NewGuid();
        Recipient = recipient;
        Channel = channel;
        Content = content;
        CreatedOn = DateTime.UtcNow;
    }
}
