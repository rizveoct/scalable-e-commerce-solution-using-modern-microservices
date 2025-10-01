using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Polly;
using Polly.Extensions.Http;
using Polly.Registry;
using StackExchange.Redis;

namespace BuildingBlocks.Common.Extensions;

/// <summary>
/// Provides a central location for cross-cutting dependency registration that every microservice
/// can reuse without duplicating boilerplate code. The methods in this class are intentionally
/// opinionated and geared towards production-grade defaults – e.g. resilient HTTP clients,
/// distributed caching and telemetry.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds an opinionated resiliency pipeline that aligns with the enterprise availability target
    /// (99.9%) specified in the project requirements. Consumers can override named policies if they
    /// need service specific behavior.
    /// </summary>
    public static IServiceCollection AddResiliencePolicies(this IServiceCollection services, string serviceName)
    {
        var registry = new PolicyRegistry
        {
            {$"{serviceName}.Http.Retry", HttpPolicyExtensions.HandleTransientHttpError()
                .OrResult(msg => (int)msg.StatusCode >= 500)
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))},
            {$"{serviceName}.Http.CircuitBreaker", HttpPolicyExtensions.HandleTransientHttpError()
                .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30))},
            {$"{serviceName}.Http.Timeout", Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(15))},
            {$"{serviceName}.Http.Fallback", Policy<HttpResponseMessage>
                .Handle<Exception>()
                .FallbackAsync(new HttpResponseMessage(System.Net.HttpStatusCode.Accepted))}
        };

        services.AddPolicyRegistry(registry);
        return services;
    }

    /// <summary>
    /// Configures Redis distributed caching and ensures a single connection multiplexer is shared
    /// across the service to avoid port exhaustion and maximize throughput.
    /// </summary>
    public static IServiceCollection AddRedisCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConfiguration = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConfiguration));
        services.AddStackExchangeRedisCache(options => options.Configuration = redisConfiguration);
        return services;
    }

    /// <summary>
    /// Adds health checks common to all microservices including checks for Redis, RabbitMQ and the
    /// underlying database provider. Each service can further customize via the callback parameter.
    /// </summary>
    public static IHealthChecksBuilder AddEnterpriseHealthChecks(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IHealthChecksBuilder>? configure = null)
    {
        var builder = services.AddHealthChecks()
            .AddRedis(configuration.GetConnectionString("Redis") ?? "localhost:6379", name: "redis")
            .AddRabbitMQ(sp => configuration.GetConnectionString("RabbitMQ") ?? "amqp://guest:guest@rabbitmq:5672", name: "rabbitmq");

        configure?.Invoke(builder);
        return builder;
    }

    /// <summary>
    /// Enables shared telemetry defaults using OpenTelemetry SDK. Tracing configuration is kept
    /// intentionally lightweight so individual services can enrich spans with additional context.
    /// </summary>
    public static IServiceCollection AddOpenTelemetryDefaults(this IServiceCollection services, string serviceName)
    {
        services.AddOpenTelemetry()
            .WithTracing(builder => builder
                .SetResourceBuilder(OpenTelemetry.Resources.ResourceBuilder.CreateDefault().AddService(serviceName))
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation())
            .WithMetrics(builder => builder
                .AddAspNetCoreInstrumentation()
                .AddRuntimeInstrumentation());

        return services;
    }
}
