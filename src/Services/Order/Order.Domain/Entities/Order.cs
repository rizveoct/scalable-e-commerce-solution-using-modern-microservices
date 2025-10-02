namespace Order.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Total { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public string Status { get; private set; } = "Pending";
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

    private Order()
    {
    }

    public Order(Guid customerId, IEnumerable<OrderItem> items)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        CreatedOn = DateTime.UtcNow;
        Items = items.ToList();
        Total = Items.Sum(item => item.Total);
    }

    public void UpdateStatus(string status)
    {
        Status = status;
    }
}

public class OrderItem
{
    public Guid ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Total => UnitPrice * Quantity;
}
