using System;
using System.Collections.Generic;
using System.Linq;
using Pharmacy.Application.DTOs;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Application.Services
{
    public class CheckoutOrderService
    {
        private readonly SalesService _salesService;
        private readonly IMedicineRepository _medicineRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly INotificationService _notificationService;

        public CheckoutOrderService(
            SalesService salesService,
            IMedicineRepository medicineRepository,
            ICustomerRepository customerRepository,
            INotificationService notificationService)
        {
            _salesService = salesService;
            _medicineRepository = medicineRepository;
            _customerRepository = customerRepository;
            _notificationService = notificationService;
        }

        public Sales CreateSale(int customerId, string address, string? notes, string paymentMethod, List<CartItem> cartItems)
        {
            var saleDetails = new List<SaleDetails>();
            foreach (var cartItem in cartItems)
            {
                var medicine = _medicineRepository.GetById(cartItem.MedicineId);
                if (medicine == null)
                    throw new Exception($"الدواء رقم {cartItem.MedicineId} غير موجود.");
                saleDetails.Add(new SaleDetails
                {
                    MedicineId = medicine.Id,
                    Quantity = cartItem.Quantity,
                    UnitPrice = medicine.Price
                });
            }

            var sale = new Sales
            {
                CustomerId = customerId,
                UserId = customerId,
                Date = DateTime.Now,
                Discount = 0,
                TotalAmount = 0,
                Status = SaleStatuses.Pending,
                PaymentMethod = paymentMethod,
                ShippingAddress = address.Trim(),
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            _salesService.ProcessSale(sale, saleDetails);

            var pointsEarned = (int)Math.Floor(sale.TotalAmount / 10);
            if (pointsEarned > 0)
            {
                var customer = _customerRepository.GetById(customerId);
                if (customer != null)
                {
                    customer.Points += pointsEarned;
                    _customerRepository.Update(customer);
                    _customerRepository.Save();
                }
            }

            _notificationService.Send(
                "طلب جديد من العملاء",
                $"تم إرسال طلب جديد بقيمة {sale.TotalAmount.ToString("0.00")} ج.م — الدفع: {paymentMethod}");

            return sale;
        }
    }
}
