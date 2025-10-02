namespace Catalog.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public decimal Price { get; private set; }
    public int AvailableStock { get; private set; }
    public string Category { get; private set; } = default!;
    public string ImageUrl { get; private set; } = default!;

    private Product()
    {
    }

    public Product(string name, string description, decimal price, int availableStock, string category, string imageUrl)
        : this(Guid.NewGuid(), name, description, price, availableStock, category, imageUrl)
    {
    }

    public Product(Guid id, string name, string description, decimal price, int availableStock, string category, string imageUrl)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        AvailableStock = availableStock;
        Category = category;
        ImageUrl = imageUrl;
    }

    public void AdjustStock(int quantity)
    {
        AvailableStock += quantity;
    }
}
