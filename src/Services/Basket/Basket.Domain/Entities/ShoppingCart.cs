namespace Basket.Domain.Entities;

public class ShoppingCart
{
    public Guid CustomerId { get; private set; }
    public IList<ShoppingCartItem> Items { get; private set; } = new List<ShoppingCartItem>();

    public ShoppingCart(Guid customerId)
    {
        CustomerId = customerId;
    }

    public void AddItem(Guid productId, decimal price, int quantity)
    {
        var existing = Items.FirstOrDefault(item => item.ProductId == productId);
        if (existing is null)
        {
            Items.Add(new ShoppingCartItem(productId, price, quantity));
        }
        else
        {
            existing.Increment(quantity);
        }
    }

    public decimal Total => Items.Sum(item => item.Total);
}

public class ShoppingCartItem
{
    public Guid ProductId { get; }
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    public decimal Total => Price * Quantity;

    public ShoppingCartItem(Guid productId, decimal price, int quantity)
    {
        ProductId = productId;
        Price = price;
        Quantity = quantity;
    }

    public void Increment(int quantity) => Quantity += quantity;
}
