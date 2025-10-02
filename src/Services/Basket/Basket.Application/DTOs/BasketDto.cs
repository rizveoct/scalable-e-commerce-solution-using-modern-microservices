namespace Basket.Application.DTOs;

public record BasketDto(Guid CustomerId, IReadOnlyCollection<BasketItemDto> Items, decimal Total);

public record BasketItemDto(Guid ProductId, decimal Price, int Quantity, decimal Total);
