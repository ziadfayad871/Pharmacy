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

            if (!context.Employees.Any())
            {
                var employees = new List<Employees>
                {
                    new Employees
                    {
                        Name = "أحمد محمد",
                        Phone = "01000000001",
                        Email = "ahmed@pharmacy.com",
                        Position = "صيدلي",
                        Salary = 12000,
                        HireDate = new DateTime(2024, 1, 15),
                        IsActive = true
                    },
                    new Employees
                    {
                        Name = "سارة خالد",
                        Phone = "01000000002",
                        Email = "sara@pharmacy.com",
                        Position = "مساعد صيدلي",
                        Salary = 8000,
                        HireDate = new DateTime(2024, 3, 1),
                        IsActive = true
                    },
                    new Employees
                    {
                        Name = "محمد حسن",
                        Phone = "01000000003",
                        Email = "mohamed@pharmacy.com",
                        Position = "أمين مخزن",
                        Salary = 7000,
                        HireDate = new DateTime(2023, 11, 20),
                        IsActive = true
                    },
                    new Employees
                    {
                        Name = "فاطمة علي",
                        Phone = "01000000004",
                        Email = "fatma@pharmacy.com",
                        Position = "كاشير",
                        Salary = 6500,
                        HireDate = new DateTime(2024, 6, 10),
                        IsActive = true
                    }
                };

                context.Employees.AddRange(employees);
            }

            context.SaveChanges();
        }
    }
}
