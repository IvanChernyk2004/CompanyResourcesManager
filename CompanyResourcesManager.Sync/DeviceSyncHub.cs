using Microsoft.AspNetCore.SignalR;

namespace CompanyResourcesManager.Sync
{
    public class DeviceSyncHub : Hub
    {
        public async Task SendDeviceUpdate(string message)
        {
            await Clients.All.SendAsync("ReceiveDeviceUpdate", message);
        }
    }
}