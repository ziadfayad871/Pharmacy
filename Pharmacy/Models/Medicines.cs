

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
        public string Name { get; set; }
        public string scientificName { get; set; }  
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal PurchasePrice { get; set; }

        public int StockQuantity { get; set; }
        public int MinimumStock { get; set; }

        public DateTime ExpiryDate { get; set; }
        public string Image { get; set; }

        public int CategoryId { get; set; }
        public Categories Category { get; set; }

        public int ManufacturerId { get; set; }
        public Manufacturers Manufacturer { get; set; }
        // Navigation Properties
        public PurchaseDetails PurchaseDetails { get; set; }


    }
}
