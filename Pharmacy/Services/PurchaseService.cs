using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Services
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
            // Check Purchase
            if (purchase == null)
                throw new ArgumentNullException(nameof(purchase));

            // Check Purchase Details
            if (purchaseDetails == null || !purchaseDetails.Any())
                throw new ArgumentException("Purchase details cannot be empty.");

            if (purchaseDetails.Any(pd => pd.Quantity <= 0))
                throw new ArgumentException("Quantity must be greater than zero.");

            if (purchaseDetails.Any(pd => pd.UnitPrice <= 0))
                throw new ArgumentException("Unit price must be greater than zero.");

            // Check Supplier
            var supplier = _suppliersRepository.GetById(purchase.SupplierId);

            if (supplier == null)
                throw new KeyNotFoundException("Supplier not found.");

            // Check Medicines + Update Stock
            foreach (var item in purchaseDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);

                if (medicine == null)
                    throw new KeyNotFoundException(
                        $"Medicine with ID {item.MedicineId} not found.");

                medicine.StockQuantity += item.Quantity;

                _medicineRepository.Update(medicine);
            }

            // Calculate Total
            purchase.TotalAmount = purchaseDetails.Sum(
                pd => pd.Quantity * pd.UnitPrice);

            // Attach Details
            purchase.PurchaseDetails = purchaseDetails;

            // Set Date
            purchase.Date = DateTime.Now;

            // Save Purchase
            _purchaseRepository.Add(purchase);

            // Save Changes
            _purchaseRepository.Save();
            _medicineRepository.Save();
        }
    }
}