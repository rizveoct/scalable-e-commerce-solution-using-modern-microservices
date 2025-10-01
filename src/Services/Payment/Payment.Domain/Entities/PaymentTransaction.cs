namespace Payment.Domain.Entities;

public class PaymentTransaction
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public string Status { get; private set; } = "Pending";
    public DateTime CreatedOn { get; private set; }

    private PaymentTransaction()
    {
    }

    public PaymentTransaction(Guid orderId, decimal amount)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
        CreatedOn = DateTime.UtcNow;
    }

    public void MarkAsCompleted() => Status = "Completed";
    public void MarkAsFailed() => Status = "Failed";
}
