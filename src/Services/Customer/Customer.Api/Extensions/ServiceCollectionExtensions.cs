using Customer.Application.Features.RegisterCustomer;
using Microsoft.Extensions.DependencyInjection;

namespace Customer.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerApplication(this IServiceCollection services)
    {
        services.AddScoped<RegisterCustomerCommandHandler>();
        return services;
    }
}
