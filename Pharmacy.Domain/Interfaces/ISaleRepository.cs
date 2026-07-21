using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface ISaleRepository : IRepository<Sales>
    {
        IEnumerable<Sales> GetTodaySales();
        IEnumerable<Sales> GetSalesByCustomer(int customerId);
        decimal GetTodayRevenue();
        Sales GetInvoice(int saleId);
    }
}
