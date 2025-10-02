using BuildingBlocks.Common.Extensions;
using BuildingBlocks.Messaging.RabbitMQ;
using BuildingBlocks.Observability;
using Catalog.Api.Extensions;
using Catalog.Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var serviceName = "CatalogService";

builder.Host.ConfigureSerilog(serviceName);

builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen()
    .AddControllers(options =>
    {
        options.Filters.Add(new ProducesResponseTypeAttribute(typeof(ProblemDetails), StatusCodes.Status500InternalServerError));
    });

builder.Services
    .AddCatalogApplication()
    .AddCatalogInfrastructure(builder.Configuration)
    .AddResiliencePolicies(serviceName)
    .AddRedisCaching(builder.Configuration)
    .AddRabbitMqEventBus(builder.Configuration)
    .AddOpenTelemetryDefaults(serviceName);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();
app.MapHealthChecks("/health");

app.Run();
