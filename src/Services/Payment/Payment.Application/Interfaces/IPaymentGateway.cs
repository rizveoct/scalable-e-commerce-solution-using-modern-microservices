using Payment.Application.DTOs;

namespace Payment.Application.Interfaces;

public interface IPaymentGateway
{
    Task<PaymentDto> ChargeAsync(Guid orderId, decimal amount, CancellationToken cancellationToken = default);
}
