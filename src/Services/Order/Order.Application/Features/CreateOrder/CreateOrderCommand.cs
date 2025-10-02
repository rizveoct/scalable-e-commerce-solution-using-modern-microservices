using Order.Application.DTOs;
using Order.Application.Interfaces;
using BuildingBlocks.Messaging.Abstractions;
using BuildingBlocks.Messaging.Events;

namespace Order.Application.Features.CreateOrder;

public sealed class CreateOrderCommand
{
    public Guid CustomerId { get; init; }
    public IEnumerable<OrderItemModel> Items { get; init; } = Array.Empty<OrderItemModel>();

    public sealed record OrderItemModel(Guid ProductId, decimal UnitPrice, int Quantity);
}

public sealed class OrderCreatedIntegrationEvent : IntegrationEvent
{
    public Guid OrderId { get; }

    public OrderCreatedIntegrationEvent(Guid orderId) => OrderId = orderId;
}

public sealed class CreateOrderCommandHandler
{
    private readonly IOrderRepository _repository;
    private readonly IEventBus _eventBus;

    public CreateOrderCommandHandler(IOrderRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task<OrderDto> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var orderDto = new OrderDto(Guid.Empty, command.CustomerId, 0, DateTime.UtcNow, "Pending");
        var created = await _repository.CreateAsync(orderDto, cancellationToken);
        await _eventBus.PublishAsync(new OrderCreatedIntegrationEvent(created.Id), cancellationToken);
        return created;
    }
}
