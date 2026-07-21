namespace Pharmacy.Domain.Entities
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Medicines> Medicines { get; set; } = new List<Medicines>();
    }
}
