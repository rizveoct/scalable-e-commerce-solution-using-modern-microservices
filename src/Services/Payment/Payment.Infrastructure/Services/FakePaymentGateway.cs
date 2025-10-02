using System.Net.Http.Json;
using Payment.Application.DTOs;
using Payment.Application.Interfaces;

namespace Payment.Infrastructure.Services;

public sealed class FakePaymentGateway : IPaymentGateway
{
    private readonly HttpClient _httpClient;

    public FakePaymentGateway(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentDto> ChargeAsync(Guid orderId, decimal amount, CancellationToken cancellationToken = default)
    {
        // Simulate request to external provider. This can later be replaced by a concrete integration.
        await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
        return new PaymentDto(Guid.NewGuid(), orderId, amount, "Completed", DateTime.UtcNow);
    }
}
