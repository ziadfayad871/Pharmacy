using Microsoft.CodeAnalysis.CSharp.Syntax;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Services
{
    public class MedicineService
    {
        private readonly IMedicineRepository _medicineRepository;
        public MedicineService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }
        public void AddMedicine(Medicines medicine)
        {
            // يتأكد إن اسم الدواء مش مكرر
            if (medicine == null)
            {
                throw new ArgumentNullException(nameof(medicine));
            }
            medicine.Image ??= string.Empty;

            if (_medicineRepository.GetAll().Any(m => m.Name == medicine.Name))
            {
                // لو الاسم مكرر يطلع رسالة خطأ
                throw new ArgumentException("this medicine already exists");

            }
            if (medicine.StockQuantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }


            // save the medicine to the database
            _medicineRepository.Add(medicine);
            // save changes to the database
            _medicineRepository.Save();

        }

        public void UpdateMedicine(Medicines medicine)
        {
            if (medicine == null)
            {
                throw new ArgumentNullException(nameof(medicine));
            }

            medicine.Image ??= string.Empty;

            if (_medicineRepository.GetAll().Any(m => m.Id != medicine.Id && m.Name == medicine.Name))
            {
                throw new ArgumentException("this medicine already exists");
            }

            if (medicine.StockQuantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }

            _medicineRepository.Update(medicine);
            _medicineRepository.Save();
        }
    }
}
