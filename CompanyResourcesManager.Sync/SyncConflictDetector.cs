using System.Text.Json;

namespace CompanyResourcesManager.Sync
{
    public class SyncConflictDetector
    {
        public SyncConflict? DetectConflict(
            int deviceId,
            string localData,
            string remoteData)
        {
            if (string.IsNullOrWhiteSpace(localData) ||
                string.IsNullOrWhiteSpace(remoteData))
            {
                return null;
            }

            using var localDocument = JsonDocument.Parse(localData);
            using var remoteDocument = JsonDocument.Parse(remoteData);

            if (JsonElement.DeepEquals(
                localDocument.RootElement,
                remoteDocument.RootElement))
            {
                return null;
            }

            return new SyncConflict
            {
                DeviceId = deviceId,
                LocalData = localData,
                RemoteData = remoteData,
                DetectedAt = DateTime.UtcNow,
                Resolution = "Pending"
            };
        }
    }
}