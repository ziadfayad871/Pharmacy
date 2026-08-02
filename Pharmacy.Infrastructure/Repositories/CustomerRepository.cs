using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Infrastructure.Repositories
{
    public class CustomerRepository : Repository<Customers>, ICustomerRepository
    {
        public CustomerRepository(PharmacyDbContext context) : base(context)
        {
        }

        public IEnumerable<Customers> GetCustomersByName(string name)
        {
            return _context.Customers
                .Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Customers? GetByEmail(string email)
        {
            return _context.Customers
                .FirstOrDefault(c => c.Email != null && c.Email == email);
        }

        public bool EmailExists(string email)
        {
            return _context.Customers
                .Any(c => c.Email != null && c.Email == email);
        }
    }
}
