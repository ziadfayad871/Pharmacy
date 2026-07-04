
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace Pharmacy.Models
 
{
    public class Medicines
    {
        /*   Id
Name
ScientificName
Description
Price
PurchasePrice
StockQuantity
MinimumStock
ExpiryDate
Image
CategoryId
    ManufacturerId*/
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string scientificName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal PurchasePrice { get; set; }

        public int StockQuantity { get; set; }
        public int MinimumStock { get; set; }

        public DateTime ExpiryDate { get; set; }
        [ValidateNever]
        public string Image { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        [ValidateNever]
        public Categories Category { get; set; } = null!;

        public int ManufacturerId { get; set; }
        [ValidateNever]
        public Manufacturers Manufacturer { get; set; } = null!;
        // Navigation Properties
        public ICollection<PurchaseDetails> PurchaseDetails { get; set; }
            = new List<PurchaseDetails>();
        public ICollection<SaleDetails> SaleDetails { get; set; }
    = new List<SaleDetails>();

    }
}
