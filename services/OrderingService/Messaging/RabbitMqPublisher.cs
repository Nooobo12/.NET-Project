using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace OrderingService.Messaging;

public class RabbitMqPublisher : IRabbitMqPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqPublisher(IConfiguration config)
    {
        var factory = new ConnectionFactory
        {
            HostName = config["RabbitMQ:Host"] ?? "localhost",
            UserName = config["RabbitMQ:User"] ?? "guest",
            Password = config["RabbitMQ:Pass"] ?? "guest"
        };

        // Retry on startup
        for (int i = 0; i < 10; i++)
        {
            try
            {
                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();
                _channel.QueueDeclare("order.created", durable: true, exclusive: false, autoDelete: false);
                return;
            }
            catch
            {
                Thread.Sleep(3000);
            }
        }

        throw new Exception("Could not connect to RabbitMQ after retries.");
    }

    public void Publish<T>(T message)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        var props = _channel.CreateBasicProperties();
        props.Persistent = true;
        _channel.BasicPublish("", "order.created", props, body);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}

public record OrderCreatedEvent(int ProductId, int Quantity);
