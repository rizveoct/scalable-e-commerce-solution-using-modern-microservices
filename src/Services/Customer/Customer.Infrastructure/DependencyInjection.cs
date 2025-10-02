using Customer.Application.Interfaces;
using Customer.Infrastructure.Persistence;
using Customer.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Customer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CustomerDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("CustomerSql") ?? "Server=sqlserver;Database=CustomerDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;"));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        return services;
    }
}
