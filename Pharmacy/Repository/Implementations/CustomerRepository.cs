using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Repository.Implementations
{
    public class CustomerRepository : Repository<Customers>, ICustomerRepository
    {
        public CustomerRepository(PharmacyDbContext context) : base(context)
        {
        }

        public IEnumerable<Customers> GetCustomersByName(string name)
        {
            // Retrieve customers whose names contain the specified name (case-insensitive)
            return _context.Customers
                .Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
