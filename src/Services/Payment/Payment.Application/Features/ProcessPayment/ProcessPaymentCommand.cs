using Payment.Application.DTOs;
using Payment.Application.Interfaces;

namespace Payment.Application.Features.ProcessPayment;

public sealed class ProcessPaymentCommand
{
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
}

public sealed class ProcessPaymentCommandHandler
{
    private readonly IPaymentGateway _gateway;

    public ProcessPaymentCommandHandler(IPaymentGateway gateway)
    {
        _gateway = gateway;
    }

    public async Task<PaymentDto> HandleAsync(ProcessPaymentCommand command, CancellationToken cancellationToken)
    {
        return await _gateway.ChargeAsync(command.OrderId, command.Amount, cancellationToken);
    }
}
