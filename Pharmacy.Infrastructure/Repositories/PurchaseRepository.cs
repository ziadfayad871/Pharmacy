using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Infrastructure.Repositories;

public class PurchaseRepository : Repository<Purchases>, IPurchaseRepository
{
    public PurchaseRepository(PharmacyDbContext context)
        : base(context)
    {
    }

    public IEnumerable<Purchases> GetPurchasesBySupplier(int supplierId)
    {
        return _context.Purchases
            .Where(p => p.SupplierId == supplierId)
            .ToList();
    }

    public decimal GetTotalPurchases()
    {
        return _context.Purchases.Sum(p => p.TotalAmount);
    }
}
