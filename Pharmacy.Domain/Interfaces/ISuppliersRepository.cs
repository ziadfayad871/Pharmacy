using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces
{
    public interface ISuppliersRepository : IRepository<Suppliers>
    {
        IEnumerable<Suppliers> GetSuppliersByName(string name);
    }
}
