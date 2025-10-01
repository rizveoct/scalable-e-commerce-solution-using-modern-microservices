namespace BuildingBlocks.Messaging.Abstractions;

/// <summary>
/// Marker contract for integration events flowing through the event bus.
/// </summary>
public interface IIntegrationEvent
{
    Guid Id { get; }
    DateTime OccurredOn { get; }
}
