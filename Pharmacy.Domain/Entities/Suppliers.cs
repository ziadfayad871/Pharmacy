namespace Pharmacy.Domain.Entities
{
    public class Suppliers
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public ICollection<Purchases> Purchases { get; set; } = new List<Purchases>();
    }
}
