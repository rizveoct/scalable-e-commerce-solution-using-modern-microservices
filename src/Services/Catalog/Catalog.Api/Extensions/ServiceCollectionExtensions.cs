using Catalog.Application.Features.CreateProduct;
using Catalog.Application.Interfaces;
using Catalog.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateProductCommandHandler>();
        return services;
    }
}
