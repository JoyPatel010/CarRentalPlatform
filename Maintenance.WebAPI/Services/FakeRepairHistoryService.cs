using Maintenance.WebAPI.Models;

namespace Maintenance.WebAPI.Services
{
    public class FakeRepairHistoryService: IRepairHistoryService
    {
        private readonly List<RepairHistoryDto> _repairs = new()
        {
            new RepairHistoryDto
            {
                Id = 1,
                VehicleId = 1,
                RepairDate = DateTime.Now.AddDays(-12),
                Description = "Oil change",
                Cost = 85.50m,
                PerformedBy = "Downtown Auto Service"
            },
            new RepairHistoryDto
            {
                Id = 2,
                VehicleId = 1,
                RepairDate = DateTime.Now.AddDays(-35),
                Description = "Brake pad replacement",
                Cost = 340.00m,
                PerformedBy = "Auto Repair Pro"
            }
        };

        public List<RepairHistoryDto> GetByVehicleId(int vehicleId)
        {
            return _repairs.Where(r => r.VehicleId == vehicleId).ToList();
        }

        public RepairHistoryDto AddRepair(RepairHistoryDto repair)
        {
            repair.Id = _repairs.Count + 1;
            _repairs.Add(repair);
            return repair;
        }
    }
}
