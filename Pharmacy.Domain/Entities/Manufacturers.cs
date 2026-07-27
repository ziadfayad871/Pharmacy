using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Domain.Entities
{
    public class Manufacturers
    {
        public int Id { get; set; }

        [Display(Name = "اسم المصنع")]
        [Required(ErrorMessage = "اسم المصنع مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "رقم الهاتف")]
        public string phone { get; set; } = string.Empty;

        public ICollection<Medicines> Medicines { get; set; } = new List<Medicines>();
    }
}
