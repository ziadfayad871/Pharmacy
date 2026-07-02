using Pharmacy.Models;

namespace Pharmacy.Repository.Interfaces
{
    public interface IPurchaseRepository : IRepository<IPurchaseRepository>
    {
        
        IEnumerable<Purchases> GetPurchasesBySupplier(int supplierId);

        decimal GetTotalPurchases();
    }
}
