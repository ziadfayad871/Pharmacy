using Microsoft.EntityFrameworkCore;
using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Repository.Implementations;
using Pharmacy.Repository.Interfaces;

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