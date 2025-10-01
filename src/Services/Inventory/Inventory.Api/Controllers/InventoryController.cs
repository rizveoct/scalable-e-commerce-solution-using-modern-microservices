using Inventory.Application.DTOs;
using Inventory.Application.Features.AdjustInventory;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/v1/inventory")]
public sealed class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _repository;
    private readonly AdjustInventoryCommandHandler _handler;

    public InventoryController(IInventoryRepository repository, AdjustInventoryCommandHandler handler)
    {
        _repository = repository;
        _handler = handler;
    }

    [HttpGet("{productId:guid}")]
    [ProducesResponseType(typeof(InventoryItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid productId, CancellationToken cancellationToken)
    {
        var inventory = await _repository.GetByProductAsync(productId, cancellationToken);
        return inventory is null ? NotFound() : Ok(inventory);
    }

    [HttpPost]
    [ProducesResponseType(typeof(InventoryItemDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Adjust([FromBody] AdjustInventoryCommand command, CancellationToken cancellationToken)
    {
        var inventory = await _handler.HandleAsync(command, cancellationToken);
        return Ok(inventory);
    }
}
