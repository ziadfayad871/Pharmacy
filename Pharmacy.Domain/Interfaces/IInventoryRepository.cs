using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface IInventoryRepository : IRepository<InventoryLogs>
    {
        IEnumerable<InventoryLogs> GetAllWithMedicine();
        InventoryLogs GetByIdWithMedicine(int id);
    }
}
