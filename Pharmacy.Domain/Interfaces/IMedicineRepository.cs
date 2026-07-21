using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface IMedicineRepository : IRepository<Medicines>
    {
        IEnumerable<Medicines> GetExpiredMedicines();
        IEnumerable<Medicines> GetLowStockMedicines();
        IEnumerable<Medicines> Search(string name);
    }
}
