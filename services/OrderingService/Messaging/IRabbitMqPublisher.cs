namespace OrderingService.Messaging;

public interface IRabbitMqPublisher
{
    void Publish<T>(T message);
}
