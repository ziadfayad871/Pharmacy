using Microsoft.EntityFrameworkCore;
using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Repository.Implementations
{
    public class SaleRepository : Repository<Sales>, ISaleRepository
    {
        public SaleRepository(PharmacyDbContext context) : base(context)
        {
        }

        public Sales GetInvoice(int saleId)
        {
            // Implement the logic to retrieve the invoice for a specific sale
            return _context.Sales
    .Include(s => s.SaleDetails)
    .FirstOrDefault(s => s.Id == saleId);

        }

        public IEnumerable<Sales> GetSalesByCustomer(int customerId)
        {
           // Implement the logic to retrieve sales by a specific customer
            return _context.Sales.Where(s => s.CustomerId == customerId).ToList();
        }

        public decimal GetTodayRevenue()
        {
            // Implement the logic to calculate today's revenue
            var today = DateTime.Today;
            return _context.Sales
                .Where(s => s.Date.Date == today)
                .Sum(s => s.TotalAmount);
        }

        public IEnumerable<Sales> GetTodaySales()
        {
            var today = DateTime.Today;
            return _context.Sales
                .Where(s => s.Date.Date == today)
                .ToList();
        }
    }
}
