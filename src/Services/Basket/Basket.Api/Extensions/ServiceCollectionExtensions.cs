using Basket.Application.Features.UpdateBasket;
using Microsoft.Extensions.DependencyInjection;

namespace Basket.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBasketApplication(this IServiceCollection services)
    {
        services.AddScoped<UpdateBasketCommandHandler>();
        return services;
    }
}
