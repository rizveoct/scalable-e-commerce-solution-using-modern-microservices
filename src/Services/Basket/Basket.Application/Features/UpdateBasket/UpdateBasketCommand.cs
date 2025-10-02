using Basket.Application.DTOs;
using Basket.Application.Interfaces;

namespace Basket.Application.Features.UpdateBasket;

public sealed class UpdateBasketCommand
{
    public Guid CustomerId { get; init; }
    public ICollection<BasketItemDto> Items { get; init; } = new List<BasketItemDto>();
}

public sealed class UpdateBasketCommandHandler
{
    private readonly IBasketRepository _repository;

    public UpdateBasketCommandHandler(IBasketRepository repository)
    {
        _repository = repository;
    }

    public async Task<BasketDto> HandleAsync(UpdateBasketCommand command, CancellationToken cancellationToken)
    {
        var dto = new BasketDto(command.CustomerId, command.Items.ToList(), command.Items.Sum(x => x.Total));
        return await _repository.UpdateAsync(dto, cancellationToken);
    }
}
