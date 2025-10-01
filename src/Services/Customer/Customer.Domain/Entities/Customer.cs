namespace Customer.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public DateTime CreatedOn { get; private set; }

    private Customer()
    {
    }

    public Customer(string email, string firstName, string lastName)
    {
        Id = Guid.NewGuid();
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        CreatedOn = DateTime.UtcNow;
    }
}
