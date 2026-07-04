using Pharmacy.Models;

namespace Pharmacy.Repository.Interfaces
{
    public interface ISuppliersRepository : IRepository<Suppliers>
    {
       IEnumerable<Suppliers> GetSuppliersByName(string name);
    }
}
