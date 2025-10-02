using System.Text;
using System.Text.Json;
using BuildingBlocks.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BuildingBlocks.Messaging.RabbitMQ;

/// <summary>
/// Minimal RabbitMQ backed event bus that supports publish/subscribe semantics. The implementation
/// keeps consumer registration lightweight by using the application's <see cref="IServiceProvider"/>
/// to resolve handlers on demand.
/// </summary>
public sealed class RabbitMqEventBus : IEventBus, IDisposable
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqEventBus> _logger;
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqEventBus(IServiceProvider serviceProvider, ILogger<RabbitMqEventBus> logger, ConnectionFactory factory)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(exchange: "enterprise_bus", type: ExchangeType.Topic, durable: true);
    }

    public async Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class, IIntegrationEvent
    {
        var payload = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType());
        var body = Encoding.UTF8.GetBytes(payload);
        var routingKey = integrationEvent.GetType().Name;

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;

        _channel.BasicPublish(exchange: "enterprise_bus", routingKey: routingKey, basicProperties: properties, body: body);
        _logger.LogInformation("Published integration event {EventName} ({EventId})", routingKey, integrationEvent.Id);
        await Task.CompletedTask;
    }

    public void Subscribe<TEvent, THandler>()
        where TEvent : class, IIntegrationEvent
        where THandler : IIntegrationEventHandler<TEvent>
    {
        var queueName = typeof(TEvent).Name.ToLowerInvariant();
        _channel.QueueDeclare(queue: queueName, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(queueName, "enterprise_bus", routingKey: typeof(TEvent).Name);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, args) =>
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<THandler>();
                var message = Encoding.UTF8.GetString(args.Body.ToArray());
                var integrationEvent = JsonSerializer.Deserialize<TEvent>(message);
                if (integrationEvent is null)
                {
                    _logger.LogWarning("Could not deserialize message for {EventName}", typeof(TEvent).Name);
                    return;
                }

                await handler.HandleAsync(integrationEvent);
                _channel.BasicAck(args.DeliveryTag, multiple: false);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed processing integration event {EventName}", typeof(TEvent).Name);
                _channel.BasicNack(args.DeliveryTag, multiple: false, requeue: false);
            }
        };

        _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
    }

    public void Dispose()
    {
        _channel.Dispose();
        _connection.Dispose();
    }
}
