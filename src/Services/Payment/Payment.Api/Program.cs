using BuildingBlocks.Common.Extensions;
using BuildingBlocks.Messaging.RabbitMQ;
using BuildingBlocks.Observability;
using Microsoft.AspNetCore.Mvc;
using Payment.Api.Extensions;
using Payment.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var serviceName = "PaymentService";

builder.Host.ConfigureSerilog(serviceName);

builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen()
    .AddControllers(options =>
    {
        options.Filters.Add(new ProducesResponseTypeAttribute(typeof(ProblemDetails), StatusCodes.Status500InternalServerError));
    });

builder.Services
    .AddPaymentApplication()
    .AddPaymentInfrastructure(builder.Configuration)
    .AddResiliencePolicies(serviceName)
    .AddRedisCaching(builder.Configuration)
    .AddRabbitMqEventBus(builder.Configuration)
    .AddOpenTelemetryDefaults(serviceName);

builder.Services.AddEnterpriseHealthChecks(builder.Configuration, health =>
    health.AddUrlGroup(new Uri("https://payments.example.com/health"), name: "external-gateway"));

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();
app.MapHealthChecks("/health");

app.Run();
