using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Features.ProcessPayment;

namespace Payment.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPaymentApplication(this IServiceCollection services)
    {
        services.AddScoped<ProcessPaymentCommandHandler>();
        return services;
    }
}
