using BuildingBlocks.Messaging.Events;

namespace Catalog.Domain.Events;

public sealed record ProductCreatedDomainEvent(Guid ProductId) : IntegrationEvent;
