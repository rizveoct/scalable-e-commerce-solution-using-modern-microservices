using Catalog.Application.DTOs;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Persistence;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly CatalogDbContext _context;

    public ProductRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Products.Find(_ => true).ToListAsync(cancellationToken);
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(ProductDto product, CancellationToken cancellationToken = default)
    {
        var entity = new Product(product.Id, product.Name, product.Description, product.Price, product.AvailableStock, product.Category, product.ImageUrl);

        await _context.Products.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return MapToDto(entity);
    }

    private static ProductDto MapToDto(Product product)
        => new(product.Id, product.Name, product.Description, product.Price, product.AvailableStock, product.Category, product.ImageUrl);
}
