using BuildingBlocks.Common.Extensions;
using BuildingBlocks.Messaging.RabbitMQ;
using BuildingBlocks.Observability;
using Customer.Api.Extensions;
using Customer.Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var serviceName = "CustomerService";

builder.Host.ConfigureSerilog(serviceName);

builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen()
    .AddControllers(options =>
    {
        options.Filters.Add(new ProducesResponseTypeAttribute(typeof(ProblemDetails), StatusCodes.Status500InternalServerError));
    });

builder.Services
    .AddCustomerApplication()
    .AddCustomerInfrastructure(builder.Configuration)
    .AddResiliencePolicies(serviceName)
    .AddRedisCaching(builder.Configuration)
    .AddRabbitMqEventBus(builder.Configuration)
    .AddOpenTelemetryDefaults(serviceName);

builder.Services.AddEnterpriseHealthChecks(builder.Configuration, health =>
    health.AddSqlServer(builder.Configuration.GetConnectionString("CustomerSql") ?? string.Empty, name: "sqlserver"));

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();
app.MapHealthChecks("/health");

app.Run();
