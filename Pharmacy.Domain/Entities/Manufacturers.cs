namespace Pharmacy.Domain.Entities
{
    public class Manufacturers
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string phone { get; set; }
        public ICollection<Medicines> Medicines { get; set; }
    }
}
