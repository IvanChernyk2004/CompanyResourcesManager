
namespace CompanyResourcesManager.Models
{
    public class Device
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string SerialNumber { get; set; } = string.Empty;

        public string Status { get; set; } = "Available";
    }
}
