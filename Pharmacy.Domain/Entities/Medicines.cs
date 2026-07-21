using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Domain.Entities
{
    public class Medicines
    {
        public int Id { get; set; }

        [Display(Name = "اسم الدواء")]
        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الاسم العلمي")]
        public string scientificName { get; set; } = string.Empty;

        [Display(Name = "الوصف")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "سعر البيع")]
        [Required(ErrorMessage = "سعر البيع مطلوب")]
        [Range(0.01, 999999, ErrorMessage = "السعر يجب أن يكون بين 0.01 و 999999")]
        public decimal Price { get; set; }

        [Display(Name = "سعر الشراء")]
        [Range(0, 999999, ErrorMessage = "سعر الشراء يجب أن يكون بين 0 و 999999")]
        public decimal PurchasePrice { get; set; }

        [Display(Name = "كمية المخزون")]
        [Required(ErrorMessage = "كمية المخزون مطلوبة")]
        [Range(0, 999999, ErrorMessage = "الكمية يجب أن تكون بين 0 و 999999")]
        public int StockQuantity { get; set; }

        [Display(Name = "الحد الأدنى للمخزون")]
        [Range(0, 999999, ErrorMessage = "الحد الأدنى يجب أن يكون بين 0 و 999999")]
        public int MinimumStock { get; set; }

        [Display(Name = "تاريخ انتهاء الصلاحية")]
        [Required(ErrorMessage = "تاريخ انتهاء الصلاحية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Display(Name = "الصورة")]
        public string Image { get; set; } = string.Empty;

        [Display(Name = "التصنيف")]
        public int CategoryId { get; set; }

        public Categories Category { get; set; } = null!;

        [Display(Name = "المصنع")]
        public int ManufacturerId { get; set; }

        public Manufacturers Manufacturer { get; set; } = null!;

        public ICollection<PurchaseDetails> PurchaseDetails { get; set; }
            = new List<PurchaseDetails>();
        public ICollection<SaleDetails> SaleDetails { get; set; }
            = new List<SaleDetails>();
    }
}
