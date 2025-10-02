using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;

namespace Inventory.Application.Features.AdjustInventory;

public sealed class AdjustInventoryCommand
{
    public Guid ProductId { get; init; }
    public int Delta { get; init; }
}

public sealed class AdjustInventoryCommandHandler
{
    private readonly IInventoryRepository _repository;

    public AdjustInventoryCommandHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public Task<InventoryItemDto> HandleAsync(AdjustInventoryCommand command, CancellationToken cancellationToken)
        => _repository.AdjustAsync(command.ProductId, command.Delta, cancellationToken);
}
