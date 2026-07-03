using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Services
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
            

                // check if the customer exists, if not create a new customer
                if (_customerRepository.GetCustomersByName(sale.Customer.Name) == null)
                {

                    throw new Exception("Customer not found.");


                }



                // Check Medicines
                foreach (var item in saleDetails)
                {
                    var medicine = _medicineRepository.GetById(item.MedicineId);

                    if (medicine == null)
                        throw new Exception("Medicine not found.");
                    // Check Stock 
                    if (medicine.StockQuantity < item.Quantity)
                        throw new Exception("Not enough stock.");
                }

                // Attach Details
                sale.SaleDetails = saleDetails;
                // Calculate Total Amount
                sale.TotalAmount = saleDetails.Sum(x => x.Quantity * x.UnitPrice);

                sale.TotalAmount -= sale.Discount;

                // Save Invoice
                _saleRepository.Add(sale);
                _saleRepository.Save();

                // Update Stock
                foreach (var item in saleDetails)
                {
                    var medicine = _medicineRepository.GetById(item.MedicineId);

                    medicine.StockQuantity -= item.Quantity;

                    _medicineRepository.Update(medicine);
                }

                _medicineRepository.Save();
            }
        }
    }

