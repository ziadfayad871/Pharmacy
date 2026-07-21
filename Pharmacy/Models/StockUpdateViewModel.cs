using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Models
{
    public class StockUpdateViewModel
    {
        public string RxCui { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        [Display(Name = "الدواء المختار")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الاسم العلمي")]
        public string ScientificName { get; set; } = string.Empty;

        [Display(Name = "ملاحظات")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "سعر البيع")]
        [Range(0.01, 999999, ErrorMessage = "السعر يجب أن يكون بين 0.01 و 999999")]
        public decimal Price { get; set; }

        [Display(Name = "سعر الشراء")]
        [Range(0, 999999, ErrorMessage = "سعر الشراء يجب أن يكون بين 0 و 999999")]
        public decimal PurchasePrice { get; set; }

        [Display(Name = "الكمية المضافة")]
        [Range(1, 999999, ErrorMessage = "الكمية المضافة يجب أن تكون بين 1 و 999999")]
        public int StockToAdd { get; set; } = 1;

        [Display(Name = "الحد الأدنى للمخزون")]
        [Range(0, 999999, ErrorMessage = "الحد الأدنى يجب أن يكون بين 0 و 999999")]
        public int MinimumStock { get; set; } = 5;

        [Display(Name = "تاريخ انتهاء الصلاحية")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);

        [Display(Name = "التصنيف")]
        [Range(1, int.MaxValue, ErrorMessage = "يرجى اختيار تصنيف")]
        public int CategoryId { get; set; }

        [Display(Name = "المصنع")]
        [Range(1, int.MaxValue, ErrorMessage = "يرجى اختيار مصنع")]
        public int ManufacturerId { get; set; }
    }
}
