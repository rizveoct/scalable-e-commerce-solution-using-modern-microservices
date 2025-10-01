using Catalog.Application.DTOs;
using Catalog.Application.Interfaces;
using Catalog.Domain.Events;
using BuildingBlocks.Messaging.Abstractions;

namespace Catalog.Application.Features.CreateProduct;

public sealed class CreateProductCommand
{
    public string Name { get; init; } = default!;
    public string Description { get; init; } = default!;
    public decimal Price { get; init; }
    public int AvailableStock { get; init; }
    public string Category { get; init; } = default!;
    public string ImageUrl { get; init; } = default!;
}

public sealed class CreateProductCommandHandler
{
    private readonly IProductRepository _repository;
    private readonly IEventBus _eventBus;

    public CreateProductCommandHandler(IProductRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task<ProductDto> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new ProductDto(Guid.NewGuid(), command.Name, command.Description, command.Price, command.AvailableStock, command.Category, command.ImageUrl);
        var created = await _repository.CreateAsync(product, cancellationToken);
        await _eventBus.PublishAsync(new ProductCreatedDomainEvent(created.Id), cancellationToken);
        return created;
    }
}
