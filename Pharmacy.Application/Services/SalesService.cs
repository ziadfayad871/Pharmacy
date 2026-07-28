using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Application.Services
{
    public class SalesService
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IMedicineRepository _medicineRepository;
        private readonly ICustomerRepository _customerRepository;
        
        public SalesService(ISaleRepository saleRepository, IMedicineRepository medicineRepository, ICustomerRepository customerRepository)
        {
            _saleRepository = saleRepository;
            _medicineRepository = medicineRepository;
            _customerRepository = customerRepository;
        }
        public void ProcessSale(Sales sale, List<SaleDetails> saleDetails)
        {
            if (_customerRepository.GetCustomersByName(sale.Customer.Name) == null)
            {
                throw new Exception("العميل غير موجود.");
            }

            foreach (var item in saleDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);

                if (medicine == null)
                    throw new Exception("الدواء غير موجود.");
                if (medicine.StockQuantity < item.Quantity)
                    throw new Exception("المخزون غير كافٍ.");
            }

            sale.SaleDetails = saleDetails;
            sale.TotalAmount = saleDetails.Sum(x => x.Quantity * x.UnitPrice);
            sale.TotalAmount -= sale.Discount;

            _saleRepository.Add(sale);
            _saleRepository.Save();

            foreach (var item in saleDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);
                medicine.StockQuantity -= item.Quantity;
                _medicineRepository.Update(medicine);
            }

            _medicineRepository.Save();
        }
        public void Updatestock(Medicines medicine)
        {
            if (medicine == null)
            {
                throw new ArgumentNullException(nameof(medicine));
            }

            var med = medicine.StockQuantity - 1;

            _medicineRepository.Update(medicine);
            _medicineRepository.Save();
        }
        public void AddSales(Sales sale)
        {

            foreach (var item in sale.SaleDetails)
            {
                var medo = _medicineRepository.GetById(item.MedicineId);
                if (medo == null)
                {
                    throw new ArgumentException($"No medicine with name {medo.Name}");

                }
                if (medo.StockQuantity < item.Quantity)
                {
                    throw new ArgumentException($"Not Enough Stock For {medo.Name}");

                }
                medo.StockQuantity -= item.Quantity;
                _medicineRepository.Update(medo);
            }
            _medicineRepository.Save();
            _saleRepository.Add(sale);
            _saleRepository.Save();
        }

    }
}
