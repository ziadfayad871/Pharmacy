using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static void Seed(PharmacyDbContext context)
        {
            if (!context.Categories.Any())
            {
                var categories = new List<Categories>
                {
                    new Categories { Name = "Pain Relief", Description = "مسكنات الألم ومضادات الالتهاب" },
                    new Categories { Name = "Antibiotics", Description = "المضادات الحيوية لمكافحة البكتيريا" },
                    new Categories { Name = "Vitamins", Description = "الفيتامينات والمكملات الغذائية" },
                    new Categories { Name = "Diabetes", Description = "أدوية علاج السكري وضبط السكر" },
                    new Categories { Name = "Heart", Description = "أدوية القلب وضغط الدم" }
                };

                context.Categories.AddRange(categories);
            }

            if (!context.Manufacturers.Any())
            {
                var manufacturers = new List<Manufacturers>
                {
                    new Manufacturers { Name = "Pfizer" , phone="012065452051" },
                    new Manufacturers { Name = "Novartis", phone="012065452054" },
                    new Manufacturers { Name = "Bayer" , phone="012065452055" },
                    new Manufacturers { Name = "Sanofi", phone="012065452056" }
                };

                context.Manufacturers.AddRange(manufacturers);
            }

            context.SaveChanges();
        }
    }
}
