using Microsoft.Extensions.DependencyInjection;
using Order.Application.Features.CreateOrder;

namespace Order.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrderApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateOrderCommandHandler>();
        return services;
    }
}
