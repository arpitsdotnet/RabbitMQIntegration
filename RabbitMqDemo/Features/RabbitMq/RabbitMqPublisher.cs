using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMqDemo.Features.RabbitMq.Models;

namespace RabbitMqDemo.Features.RabbitMq;

public interface IRabbitMqPublisher
{
    Task PublishAsync<T>(T message);
}

public class RabbitMqPublisher : IRabbitMqPublisher
{
    private readonly RabbitMqSettings _settings;
    private readonly IRabbitMqConnection _connection;

    public RabbitMqPublisher(
        IOptions<RabbitMqSettings> options,
        IRabbitMqConnection connection)
    {
        _settings = options.Value;
        _connection = connection;
    }

    public async Task PublishAsync<T>(T message)
    {
        var connection = await _connection.GetConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: _settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: _settings.QueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.RoutingKey);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        var props = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync(
            exchange: _settings.ExchangeName,
            routingKey: _settings.RoutingKey,
            mandatory: false,
            basicProperties: props,
            body: body);
    }
}
