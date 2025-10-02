using Inventory.Application.Features.AdjustInventory;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryApplication(this IServiceCollection services)
    {
        services.AddScoped<AdjustInventoryCommandHandler>();
        return services;
    }
}
