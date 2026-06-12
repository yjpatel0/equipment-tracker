using EquipmentApi.Models;

namespace EquipmentApi.Services
{
    // Defines the contract for equipment data operations.
    // Designed so it can later be swapped for a MongoDB-backed implementation
    // without changing the controller (a small taste of microservice-style separation).
    public interface IEquipmentService
    {
        Task<List<Equipment>> GetAllAsync();
        Task<Equipment?> GetByIdAsync(int id);
        Task<Equipment> CreateAsync(EquipmentDto dto);
        Task<bool> UpdateAsync(int id, EquipmentDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<Equipment>> GetByStatusAsync(string status);
    }

    // Simple in-memory implementation so the project runs with zero external
    // dependencies. Swap this for MongoEquipmentService once you're ready
    // to add MongoDB (see README for the upgrade path).
    public class InMemoryEquipmentService : IEquipmentService
    {
        private readonly List<Equipment> _equipment = new()
        {
            new Equipment { Id = 1, Name = "Linear Slot Diffuser - LSD200", Category = "Diffuser", Location = "Winnipeg Plant - Line 1", Status = "Active", InstalledDate = new DateTime(2023, 3, 15) },
            new Equipment { Id = 2, Name = "VAV Controller - VC400", Category = "Controller", Location = "Winnipeg Plant - Line 2", Status = "Maintenance", InstalledDate = new DateTime(2022, 11, 1), LastInspectionDate = new DateTime(2026, 5, 1) },
            new Equipment { Id = 3, Name = "Noise Attenuator - NA150", Category = "Acoustic", Location = "Winnipeg Plant - Line 3", Status = "Active", InstalledDate = new DateTime(2024, 6, 20) },
        };

        private int _nextId = 4;

        public Task<List<Equipment>> GetAllAsync() => Task.FromResult(_equipment);

        public Task<Equipment?> GetByIdAsync(int id) =>
            Task.FromResult(_equipment.FirstOrDefault(e => e.Id == id));

        public Task<Equipment> CreateAsync(EquipmentDto dto)
        {
            var equipment = new Equipment
            {
                Id = _nextId++,
                Name = dto.Name,
                Category = dto.Category,
                Location = dto.Location,
                Status = dto.Status,
                InstalledDate = dto.InstalledDate,
                LastInspectionDate = dto.LastInspectionDate
            };
            _equipment.Add(equipment);
            return Task.FromResult(equipment);
        }

        public Task<bool> UpdateAsync(int id, EquipmentDto dto)
        {
            var existing = _equipment.FirstOrDefault(e => e.Id == id);
            if (existing == null) return Task.FromResult(false);

            existing.Name = dto.Name;
            existing.Category = dto.Category;
            existing.Location = dto.Location;
            existing.Status = dto.Status;
            existing.InstalledDate = dto.InstalledDate;
            existing.LastInspectionDate = dto.LastInspectionDate;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var existing = _equipment.FirstOrDefault(e => e.Id == id);
            if (existing == null) return Task.FromResult(false);
            _equipment.Remove(existing);
            return Task.FromResult(true);
        }

        public Task<List<Equipment>> GetByStatusAsync(string status) =>
            Task.FromResult(_equipment.Where(e => e.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList());
    }
}
