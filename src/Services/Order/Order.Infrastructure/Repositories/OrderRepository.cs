using Microsoft.EntityFrameworkCore;
using Order.Application.DTOs;
using Order.Application.Interfaces;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> CreateAsync(OrderDto order, CancellationToken cancellationToken = default)
    {
        var entity = new Domain.Entities.Order(order.CustomerId, new List<Domain.Entities.OrderItem>());
        _context.Orders.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return new OrderDto(entity.Id, entity.CustomerId, entity.Total, entity.CreatedOn, entity.Status);
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Orders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? null : new OrderDto(entity.Id, entity.CustomerId, entity.Total, entity.CreatedOn, entity.Status);
    }

    public async Task UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Orders.FirstAsync(x => x.Id == id, cancellationToken);
        entity.UpdateStatus(status);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
