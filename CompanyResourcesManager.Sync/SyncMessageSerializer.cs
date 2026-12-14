using Newtonsoft.Json;

namespace CompanyResourcesManager.Sync
{
    public class SyncMessageSerializer
    {
        public string Serialize(SyncMessage message)
        {
            return JsonConvert.SerializeObject(message);
        }

        public SyncMessage? Deserialize(string json)
        {
            return JsonConvert.DeserializeObject<SyncMessage>(json);
        }
    }
}