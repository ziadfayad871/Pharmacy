using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Infrastructure.Repositories;

public class InventoryRepository : Repository<InventoryLogs>, IInventoryRepository
{
    public InventoryRepository(PharmacyDbContext context)
        : base(context)
    {
    }

    public IEnumerable<InventoryLogs> GetAllWithMedicine()
    {
        return _context.InventoryLogs
            .Include(i => i.Medicine)
            .OrderByDescending(i => i.Date)
            .ToList();
    }

    public InventoryLogs GetByIdWithMedicine(int id)
    {
        return _context.InventoryLogs
            .Include(i => i.Medicine)
            .FirstOrDefault(i => i.Id == id);
    }
}
