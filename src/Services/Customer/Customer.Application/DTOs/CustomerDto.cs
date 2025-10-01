namespace Customer.Application.DTOs;

public record CustomerDto(Guid Id, string Email, string FirstName, string LastName, DateTime CreatedOn);
