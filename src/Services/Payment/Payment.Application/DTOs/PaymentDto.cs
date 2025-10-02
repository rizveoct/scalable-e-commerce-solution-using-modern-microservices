namespace Payment.Application.DTOs;

public record PaymentDto(Guid Id, Guid OrderId, decimal Amount, string Status, DateTime CreatedOn);
