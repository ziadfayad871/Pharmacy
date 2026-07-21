using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Application.Services
{
    public class PurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IMedicineRepository _medicineRepository;
        private readonly ISuppliersRepository _suppliersRepository;

        public PurchaseService(
            IPurchaseRepository purchaseRepository,
            IMedicineRepository medicineRepository,
            ISuppliersRepository suppliersRepository)
        {
            _purchaseRepository = purchaseRepository;
            _medicineRepository = medicineRepository;
            _suppliersRepository = suppliersRepository;
        }

        public void AddPurchase(Purchases purchase, List<PurchaseDetails> purchaseDetails)
        {
            if (purchase == null)
                throw new ArgumentNullException(nameof(purchase));

            if (purchaseDetails == null || !purchaseDetails.Any())
                throw new ArgumentException("تفاصيل الشراء لا يمكن أن تكون فارغة.");

            if (purchaseDetails.Any(pd => pd.Quantity <= 0))
                throw new ArgumentException("الكمية يجب أن تكون أكبر من صفر.");

            if (purchaseDetails.Any(pd => pd.UnitPrice <= 0))
                throw new ArgumentException("سعر الوحدة يجب أن يكون أكبر من صفر.");

            var supplier = _suppliersRepository.GetById(purchase.SupplierId);

            if (supplier == null)
                throw new KeyNotFoundException("المورد غير موجود.");

            foreach (var item in purchaseDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);

                if (medicine == null)
                    throw new KeyNotFoundException(
                        $"الدواء ذو المعرف {item.MedicineId} غير موجود.");

                medicine.StockQuantity += item.Quantity;
                _medicineRepository.Update(medicine);
            }

            purchase.TotalAmount = purchaseDetails.Sum(
                pd => pd.Quantity * pd.UnitPrice);

            purchase.PurchaseDetails = purchaseDetails;
            purchase.Date = DateTime.Now;

            _purchaseRepository.Add(purchase);
            _purchaseRepository.Save();
            _medicineRepository.Save();
        }
    }
}
