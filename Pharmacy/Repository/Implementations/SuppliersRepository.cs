using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Repository.Implementations
{
    public class SuppliersRepository : Repository<Suppliers> , ISuppliersRepository

    {
        public SuppliersRepository(PharmacyDbContext context) : base(context)
        {
        }

        public void Add(Suppliers entity)
        {
            // Add a new supplier to the database
            _context.Suppliers.Add(entity);
        }

        public void DeleteById(Suppliers entity)
        {
            // Delete a supplier by its ID
            _context.Suppliers.Remove(entity);
        }

        public IEnumerable<Suppliers> GetAll()
        {
            // Retrieve all suppliers from the database
            return new List<Suppliers>();
        }

        public Suppliers GetById(int id)
        {
            // Retrieve a supplier by its ID
            return _context.Suppliers.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Suppliers> GetSuppliersByName(string name)
        {
            // Retrieve suppliers whose names contain the specified name (case-insensitive)
            return _context.Suppliers
                .Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void Save()
        {
            // Save changes to the database
            _context.SaveChanges();
        }

        public void Update(Suppliers entity)
        {
            // Update a supplier in the database
            _context.Suppliers.Update(entity);
        }
    }
}
