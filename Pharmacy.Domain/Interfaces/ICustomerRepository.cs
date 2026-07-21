using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface ICustomerRepository : IRepository<Customers>
    {
        IEnumerable<Customers> GetCustomersByName(string name);
    }
}
