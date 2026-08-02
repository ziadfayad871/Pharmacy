using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface ICustomerRepository : IRepository<Customers>
    {
        IEnumerable<Customers> GetCustomersByName(string name);
        Customers? GetByEmail(string email);
        bool EmailExists(string email);
    }
}
