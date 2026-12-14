namespace CompanyResourcesManager.Sync
{
    public class SyncMessage
    {
        public int DeviceId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}