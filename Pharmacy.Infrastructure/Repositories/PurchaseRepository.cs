using Microsoft.EntityFrameworkCore;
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

    public decimal GetTotalPurchases( int supplierId)
    {
        return _context.Purchases.Where(p => p.SupplierId == supplierId).Sum(x => x.TotalAmount);
    }

    public Purchases GetByIdWithDetails(int id)
    {
        return _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.PurchaseDetails)
                .ThenInclude(pd => pd.Medicine)
            .FirstOrDefault(p => p.Id == id);
    }
}
