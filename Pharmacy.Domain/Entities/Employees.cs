using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Domain.Entities
{
    public class Employees
    {
        public int Id { get; set; }

        [Display(Name = "اسم الموظف")]
        [Required(ErrorMessage = "اسم الموظف مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم لا يتجاوز 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "رقم الهاتف")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [Display(Name = "البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "بريد إلكتروني غير صالح")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Display(Name = "الوظيفة")]
        [Required(ErrorMessage = "الوظيفة مطلوبة")]
        [StringLength(50)]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "الراتب")]
        [Range(0, double.MaxValue, ErrorMessage = "الراتب لا يمكن أن يكون سالباً")]
        public decimal Salary { get; set; }

        [Display(Name = "تاريخ التعيين")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Today;

        [Display(Name = "نشط")]
        public bool IsActive { get; set; } = true;

        public DateTime? CreatedAt { get; set; } = DateTime.Now;
    }
}
