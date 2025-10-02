using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<Inventory.Domain.Entities.InventoryItem> InventoryItems => Set<Inventory.Domain.Entities.InventoryItem>();
}
