namespace Pharmacy.Repository.Interfaces
{
    public interface IRepository<T> where T : class
    {
      //  GetAll()
      IEnumerable<T> GetAll();

        // GetById()
            T GetById(int id);

     //   Add()
     void Add(T entity);
        // Update()
        void Update(T entity);
// Delete()
             void DeleteById(T entity);
       //  Save()
       void Save();
    }
}
