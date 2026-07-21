using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Domain.Entities
{
    public class Categories
    {
        public int Id { get; set; }

        [Display(Name = "اسم التصنيف")]
        [Required(ErrorMessage = "اسم التصنيف مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        public ICollection<Medicines> Medicines { get; set; } = new List<Medicines>();
    }
}
