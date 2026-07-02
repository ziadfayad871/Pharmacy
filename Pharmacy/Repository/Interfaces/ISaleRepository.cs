using Pharmacy.Models;

namespace Pharmacy.Repository.Interfaces
{
    public interface ISaleRepository : IRepository<Sales>
    {
        
        IEnumerable<Sales> GetTodaySales();

        IEnumerable<Sales> GetSalesByCustomer(int customerId);

        decimal GetTodayRevenue();

        Sales GetInvoice(int saleId);

    }
}
