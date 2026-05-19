using System.Text;
using System.Text.Json;
using CatalogService.Application.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CatalogService.Infrastructure.Messaging;

public class OrderCreatedConsumer(IServiceScopeFactory scopeFactory, IConfiguration config) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = config["RabbitMQ:Host"] ?? "localhost",
            UserName = config["RabbitMQ:User"] ?? "guest",
            Password = config["RabbitMQ:Pass"] ?? "guest"
        };

        IConnection? connection = null;
        IModel? channel = null;

        for (int i = 0; i < 10; i++)
        {
            try
            {
                connection = factory.CreateConnection();
                channel = connection.CreateModel();
                break;
            }
            catch { Thread.Sleep(3000); }
        }

        if (channel == null) return Task.CompletedTask;

        channel.QueueDeclare("order.created", durable: true, exclusive: false, autoDelete: false);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            var evt = JsonSerializer.Deserialize<OrderCreatedEvent>(body);
            if (evt == null) return;

            using var scope = scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<ProductService>();
            await service.DecreaseStockAsync(evt.ProductId, evt.Quantity);

            channel.BasicAck(ea.DeliveryTag, false);
        };

        channel.BasicConsume("order.created", autoAck: false, consumer: consumer);

        stoppingToken.Register(() =>
        {
            channel?.Close();
            connection?.Close();
        });

        return Task.CompletedTask;
    }
}

public record OrderCreatedEvent(int ProductId, int Quantity);
