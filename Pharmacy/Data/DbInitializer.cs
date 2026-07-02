
    using Pharmacy.Models;


    
    namespace Pharmacy.Data
    {
        public static class DbInitializer
        {
            public static void Seed(PharmacyDbContext context)
            {
                // لو فيه بيانات بالفعل، اخرج
                if (context.Categories.Any())
                    return;

                var categories = new List<Categories>
            {
                new Categories { Name = "Pain Relief" },
                new Categories { Name = "Antibiotics" },
                new Categories { Name = "Vitamins" },
                new Categories { Name = "Diabetes" },
                new Categories { Name = "Heart" }
            };

                context.Categories.AddRange(categories);
                context.SaveChanges();
            }
        }
    }

