using Pharmacy.Models;

namespace Pharmacy.Repository.Interfaces
{
    public interface IMedicineRepository : IRepository<Medicines>
    {
        IEnumerable<Medicines> GetExpiredMedicines();
        // GetMedicinesByLowStock(int threshold);


        IEnumerable<Medicines> GetLowStockMedicines();
        // GetMedicinesByName(string name);
        IEnumerable<Medicines> Search(string name);
    }
}
