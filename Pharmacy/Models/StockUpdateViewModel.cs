using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Models
{
    public class StockUpdateViewModel
    {
        public string RxCui { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string ScientificName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [Range(0, 999999)]
        public decimal PurchasePrice { get; set; }

        [Range(1, 999999)]
        public int StockToAdd { get; set; } = 1;

        [Range(0, 999999)]
        public int MinimumStock { get; set; } = 5;

        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue)]
        public int ManufacturerId { get; set; }
    }
}
