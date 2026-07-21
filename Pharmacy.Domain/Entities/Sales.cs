namespace Pharmacy.Domain.Entities
{
    public class Sales
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public ICollection<SaleDetails> SaleDetails { get; set; } = new List<SaleDetails>();
        public Customers Customer { get; set; }
    }
}
