using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

public interface IInventoryRepository
{
    Task<InventoryItemDto?> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<InventoryItemDto> AdjustAsync(Guid productId, int delta, CancellationToken cancellationToken = default);
}
