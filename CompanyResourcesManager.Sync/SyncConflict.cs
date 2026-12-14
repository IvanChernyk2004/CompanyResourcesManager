namespace CompanyResourcesManager.Sync
{
    public class SyncConflict
    {
        public int DeviceId { get; set; }

        public string LocalData { get; set; } = string.Empty;

        public string RemoteData { get; set; } = string.Empty;

        public DateTime DetectedAt { get; set; } = DateTime.UtcNow;

        public string Resolution { get; set; } = "Pending";
    }
}