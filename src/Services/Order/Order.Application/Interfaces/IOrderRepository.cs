using Order.Application.DTOs;

namespace Order.Application.Interfaces;

public interface IOrderRepository
{
    Task<OrderDto> CreateAsync(OrderDto order, CancellationToken cancellationToken = default);
    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
}
