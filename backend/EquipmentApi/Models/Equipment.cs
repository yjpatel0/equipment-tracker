namespace EquipmentApi.Models
{
    // Represents a single piece of equipment / asset in the inventory
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // e.g. "Air Diffuser", "Sensor", "Controller"
        public string Location { get; set; } = string.Empty; // e.g. "Winnipeg Plant - Line 3"
        public string Status { get; set; } = "Active";       // Active, Maintenance, Decommissioned
        public DateTime InstalledDate { get; set; }
        public DateTime? LastInspectionDate { get; set; }
    }

    // DTO used when creating or updating equipment from the front-end
    public class EquipmentDto
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public DateTime InstalledDate { get; set; }
        public DateTime? LastInspectionDate { get; set; }
    }
}
