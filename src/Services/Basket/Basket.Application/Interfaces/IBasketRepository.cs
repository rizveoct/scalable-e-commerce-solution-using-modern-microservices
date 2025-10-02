using Basket.Application.DTOs;

namespace Basket.Application.Interfaces;

public interface IBasketRepository
{
    Task<BasketDto?> GetAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<BasketDto> UpdateAsync(BasketDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid customerId, CancellationToken cancellationToken = default);
}
