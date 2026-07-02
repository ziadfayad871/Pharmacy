using Pharmacy.Models;

namespace Pharmacy.Repository.Interfaces
{
    public interface IPurchaseRepository : IRepository<Purchases>
    {
        
        IEnumerable<Purchases> GetPurchasesBySupplier(int supplierId);

        decimal GetTotalPurchases();
    }
}
