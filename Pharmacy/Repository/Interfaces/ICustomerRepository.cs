using Pharmacy.Models;

namespace Pharmacy.Repository.Interfaces
{
    public interface ICustomerRepository : IRepository<Customers>
    {
        // Name
        IEnumerable<Customers> GetCustomersByName(string name);
       

        
       
       
    }
}
