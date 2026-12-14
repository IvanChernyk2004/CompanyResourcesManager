using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;

namespace CompanyResourcesManager.Sync
{
    public class RabbitMqBackgroundService : BackgroundService
    {
        private readonly RabbitMqConsumer _consumer;
        private readonly IHubContext<DeviceSyncHub> _hubContext;

        public RabbitMqBackgroundService(
            RabbitMqConsumer consumer,
            IHubContext<DeviceSyncHub> hubContext)
        {
            _consumer = consumer;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await _consumer.StartConsumingAsync(
                message => _hubContext.Clients.All.SendAsync(
                    "ReceiveDeviceUpdate",
                    message,
                    stoppingToken));

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
    }
}