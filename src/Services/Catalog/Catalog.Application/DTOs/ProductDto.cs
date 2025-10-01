namespace Catalog.Application.DTOs;

public record ProductDto(Guid Id, string Name, string Description, decimal Price, int AvailableStock, string Category, string ImageUrl);
