namespace Inventory.Application.DTOs;

public record InventoryItemDto(Guid Id, Guid ProductId, int Quantity);
