using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMqDemo.Features.RabbitMq.Models;

namespace RabbitMqDemo.Features.RabbitMq;

public interface IRabbitMqConnection
{
    Task<IConnection> GetConnectionAsync();
}

public class RabbitMqConnection : IRabbitMqConnection
{
    private readonly RabbitMqSettings _settings;
    private IConnection? _connection;

    public RabbitMqConnection(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
    }

    public async Task<IConnection> GetConnectionAsync()
    {
        if (_connection is not null && _connection.IsOpen)
            return _connection;

        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            UserName = _settings.UserName,
            Password = _settings.Password
        };

        _connection = await factory.CreateConnectionAsync();
        return _connection;
    }
}
