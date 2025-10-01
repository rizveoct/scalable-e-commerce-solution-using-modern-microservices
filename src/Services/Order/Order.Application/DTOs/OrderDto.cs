namespace Order.Application.DTOs;

public record OrderDto(Guid Id, Guid CustomerId, decimal Total, DateTime CreatedOn, string Status);
