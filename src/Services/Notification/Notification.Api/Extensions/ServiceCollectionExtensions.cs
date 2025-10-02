using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Features.SendNotification;

namespace Notification.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationApplication(this IServiceCollection services)
    {
        services.AddScoped<SendNotificationCommandHandler>();
        return services;
    }
}
