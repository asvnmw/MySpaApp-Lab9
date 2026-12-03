using RabbitMQ.Client;
using System.Text;

namespace MySpaApp;

public class MessagePublisher
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public MessagePublisher()
    {
        var factory = new ConnectionFactory { HostName = "rabbitmq" };
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        
        _channel.QueueDeclareAsync(queue: "hello", durable: false,
            exclusive: false, autoDelete: false, arguments: null)
            .GetAwaiter().GetResult();
    }

    public async Task PublishAsync(string message)
    {
        var body = Encoding.UTF8.GetBytes(message);
        await _channel.BasicPublishAsync(exchange: string.Empty,
            routingKey: "hello", body: body);
    }
}