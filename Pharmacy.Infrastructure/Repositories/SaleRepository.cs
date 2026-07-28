using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Infrastructure.Repositories
{
    public class SaleRepository : Repository<Sales>, ISaleRepository
    {
      

        public SaleRepository(PharmacyDbContext context) : base(context)
        {
        }

        public Sales GetInvoice(int saleId)
        {
            return _context.Sales
                .Include(s => s.SaleDetails)
                .FirstOrDefault(s => s.Id == saleId);
        }

        public IEnumerable<Sales> GetSalesByCustomer(int customerId)
        {
            return _context.Sales.Where(s => s.CustomerId == customerId).ToList();
        }

        public decimal GetTodayRevenue()
        {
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