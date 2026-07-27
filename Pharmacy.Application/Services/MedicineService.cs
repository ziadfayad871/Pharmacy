using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Application.Services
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
            if (medicine == null)
            {
                throw new ArgumentNullException(nameof(medicine));
            }
            medicine.Image ??= string.Empty;

            if (_medicineRepository.GetAll().Any(m => m.Name == medicine.Name))
            {
                throw new ArgumentException("هذا الدواء موجود بالفعل");
            }
            if (medicine.StockQuantity < 0)
            {
                throw new ArgumentException("الكمية لا يمكن أن تكون سالبة.");
            }

            _medicineRepository.Add(medicine);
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
                throw new ArgumentException("هذا الدواء موجود بالفعل");
            }

            if (medicine.StockQuantity < 0)
            {
                throw new ArgumentException("الكمية لا يمكن أن تكون سالبة.");
            }

            _medicineRepository.Update(medicine);
            _medicineRepository.Save();
        }
       
    }
}
