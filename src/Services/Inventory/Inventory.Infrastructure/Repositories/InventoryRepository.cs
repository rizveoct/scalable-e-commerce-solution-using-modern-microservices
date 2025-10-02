using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly InventoryDbContext _context;

    public InventoryRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryItemDto?> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.InventoryItems.AsNoTracking().FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        return entity is null ? null : new InventoryItemDto(entity.Id, entity.ProductId, entity.Quantity);
    }

    public async Task<InventoryItemDto> AdjustAsync(Guid productId, int delta, CancellationToken cancellationToken = default)
    {
        var entity = await _context.InventoryItems.FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        if (entity is null)
        {
            entity = new Inventory.Domain.Entities.InventoryItem(productId, delta);
            _context.InventoryItems.Add(entity);
        }
        else
        {
            entity.Adjust(delta);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return new InventoryItemDto(entity.Id, entity.ProductId, entity.Quantity);
    }
}
