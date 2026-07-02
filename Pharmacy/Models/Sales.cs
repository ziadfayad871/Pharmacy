
namespace Pharmacy.Models
{
    public class Sales
    {
     //   Id
        public int Id { get; set; }
        // CustomerId
        public int CustomerId { get; set; }
        // UserId
        public int UserId { get; set; }
        // Date
        public DateTime Date { get; set; }
        // TotalAmount
        public decimal TotalAmount { get; set; }
        // Discount
        public decimal Discount { get; set; }
        // related SaleDetails  
        public ICollection<SaleDetails> SaleDetails { get; set; } = new List<SaleDetails>();
        public Customers Customer { get; set; }

      

    }
}
