using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Application.Services
{
    public class SalesService
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IMedicineRepository _medicineRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IRepository<InventoryLogs> _inventoryRepository;

        public SalesService(
            ISaleRepository saleRepository,
            IMedicineRepository medicineRepository,
            ICustomerRepository customerRepository,
            IRepository<InventoryLogs> inventoryRepository)
        {
            _saleRepository = saleRepository;
            _medicineRepository = medicineRepository;
            _customerRepository = customerRepository;
            _inventoryRepository = inventoryRepository;
        }

        public void ProcessSale(Sales sale, IEnumerable<SaleDetails> saleDetails)
        {
            if (sale == null)
                throw new ArgumentNullException(nameof(sale));

            if (saleDetails == null || !saleDetails.Any())
                throw new ArgumentException("تفاصيل البيع لا يمكن أن تكون فارغة.");

            var customer = _customerRepository.GetById(sale.CustomerId);

            if (customer == null)
                throw new Exception("العميل غير موجود.");

            foreach (var item in saleDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);

                if (medicine == null)
                    throw new Exception($"الدواء رقم {item.MedicineId} غير موجود.");

                if (medicine.StockQuantity < item.Quantity)
                    throw new Exception($"المخزون غير كافٍ للدواء {medicine.Name}.");
            }

            sale.SaleDetails = saleDetails.ToList();
            sale.TotalAmount = saleDetails.Sum(x => x.Quantity * x.UnitPrice) - sale.Discount;
            sale.Date = DateTime.Now;

            _saleRepository.Add(sale);

            foreach (var item in saleDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);

                int stockBefore = medicine.StockQuantity;

                medicine.StockQuantity -= item.Quantity;

                _medicineRepository.Update(medicine);

                _inventoryRepository.Add(new InventoryLogs
                {
                    MedicineId = medicine.Id,
                    Type = "Sale",
                    Quantity = item.Quantity,
                    StockBefore = stockBefore,
                    StockAfter = medicine.StockQuantity,
                    Date = DateTime.Now
                });
            }

            _saleRepository.Save();
            _medicineRepository.Save();
            _inventoryRepository.Save();
        }
    }
}