using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMqDemo.Features.RabbitMq.Models;

namespace RabbitMqDemo.Features.RabbitMq;

public class RabbitMqConsumer : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(5); // Change interval here
    private readonly RabbitMqSettings _settings;
    private readonly IRabbitMqConnection _connection;
    private IChannel? _channel;

    public RabbitMqConsumer(
        IOptions<RabbitMqSettings> options,
        IRabbitMqConnection connection)
    {
        _settings = options.Value;
        _connection = connection;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var conn = await _connection.GetConnectionAsync();
        _channel = await conn.CreateChannelAsync();

        await _channel.ExchangeDeclareAsync(
            _settings.ExchangeName, 
            ExchangeType.Direct,
            durable: true);

        await _channel.QueueDeclareAsync(
            _settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await _channel.QueueBindAsync(
            _settings.QueueName,
            _settings.ExchangeName,
            _settings.RoutingKey);

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            var message = Encoding.UTF8.GetString(args.Body.ToArray());

            await Task.Delay(_interval);

            Console.WriteLine($"Received Message: {message}");

            await _channel.BasicAckAsync(args.DeliveryTag, false);
        };

        await _channel.BasicConsumeAsync(
            queue: _settings.QueueName,
            autoAck: false,
            consumer: consumer);

        //return Task.CompletedTask;
    }
}
