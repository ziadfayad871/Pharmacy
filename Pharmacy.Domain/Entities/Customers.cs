using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Domain.Entities
{
    public class Customers
    {
        public int Id { get; set; }

        [Display(Name = "اسم العميل")]
        [Required(ErrorMessage = "اسم العميل مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        public string? Email { get; set; }

        public string? PasswordHash { get; set; }

        [Display(Name = "النقاط")]
        public int Points { get; set; }
    }
}
