
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace CompanyResourcesManager.Sync
{
    public class RabbitMqConsumer
    {
        public async Task StartConsumingAsync(
            Func<string, Task> onMessageReceived)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "company_resources",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, eventArgs) =>
            {
                var message = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

                await onMessageReceived(message);

                await channel.BasicAckAsync(
                    deliveryTag: eventArgs.DeliveryTag,
                    multiple: false);
            };

            await channel.BasicConsumeAsync(
                queue: "company_resources",
                autoAck: false,
                consumer: consumer);
        }
    }
}
