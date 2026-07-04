using Microsoft.EntityFrameworkCore;
using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Repository.Implementations
{
    public class MedicineRepository : Repository<Medicines>, IMedicineRepository
    {
        public MedicineRepository(PharmacyDbContext context) : base(context)
        {
        }

        public override IEnumerable<Medicines> GetAll()
        {
            return _context.Medicines
                .AsNoTracking()
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .ToList();
        }

        public override Medicines GetById(int id)
        {
            return _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .FirstOrDefault(m => m.Id == id);
        }

        public IEnumerable<Medicines> GetExpiredMedicines()
        {
            return _context.Medicines.Where(m => m.ExpiryDate < DateTime.Now).ToList();


        }

        public IEnumerable<Medicines> GetLowStockMedicines()
        {
            // Define a threshold for low stock
            return _context.Medicines.Where(m => m.StockQuantity < m.MinimumStock).ToList();

        }

        public IEnumerable<Medicines> Search(string name)
        {
            // Search for medicines by name (case-insensitive)
            return _context.Medicines
                .Where(m => EF.Functions.Like(m.Name, $"%{name}%"))
                .ToList();
        }
    }
}
