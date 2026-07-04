using Microsoft.EntityFrameworkCore;
using Pharmacy.Data;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Repository.Implementations
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly PharmacyDbContext _context;
        protected readonly DbSet<T> _dbSet;
        // Constructor to initialize the repository with the database context
        public Repository(PharmacyDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        // Add a new entity to the database
        public virtual void Add(T entity)
        {
            // Add the entity to the DbSet
            _dbSet.Add(entity);
        }

        // Delete an entity from the database by its ID

        public virtual void DeleteById(T entity)
        {
           // Remove the entity from the DbSet
            _dbSet.Remove(entity);
        }

        public virtual IEnumerable<T> GetAll()
        {
            // Retrieve all entities from the DbSet
            return _dbSet.ToList();
        }

        public virtual T GetById(int id)
        {
            // Find an entity by its ID in the DbSet
           return _dbSet.Find(id);
        }

        public virtual void Save()
        {
         // Save changes to the database
            _context.SaveChanges(); 
        }

        public virtual void Update(T entity)
        {
            // Update an existing entity in the DbSet
            _dbSet.Update(entity);
        }
    }
}
