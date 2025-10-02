using Basket.Application.DTOs;
using Basket.Application.Features.UpdateBasket;
using Basket.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers;

[ApiController]
[Route("api/v1/baskets")]
public sealed class BasketsController : ControllerBase
{
    private readonly IBasketRepository _repository;
    private readonly UpdateBasketCommandHandler _handler;

    public BasketsController(IBasketRepository repository, UpdateBasketCommandHandler handler)
    {
        _repository = repository;
        _handler = handler;
    }

    [HttpGet("{customerId:guid}")]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid customerId, CancellationToken cancellationToken)
    {
        var basket = await _repository.GetAsync(customerId, cancellationToken);
        return basket is null ? NotFound() : Ok(basket);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] UpdateBasketCommand command, CancellationToken cancellationToken)
    {
        var basket = await _handler.HandleAsync(command, cancellationToken);
        return Ok(basket);
    }

    [HttpDelete("{customerId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid customerId, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(customerId, cancellationToken);
        return NoContent();
    }
}
