using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface IPurchaseRepository : IRepository<Purchases>
    {
        IEnumerable<Purchases> GetPurchasesBySupplier(int supplierId);
        decimal GetTotalPurchases(int supplierId);
        Purchases GetByIdWithDetails(int id);
    }
}
