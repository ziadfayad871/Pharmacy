using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Hubs;
using Pharmacy.Domain.Entities;
using Pharmacy.Models;
using System.Diagnostics;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly PharmacyDbContext _context;
        private readonly IHubContext<PharmacyHub> _hubContext;

        public DashboardController(PharmacyDbContext context, IHubContext<PharmacyHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            await CreateMissingLowStockNotificationsAsync();

            var now = DateTime.Now;
            var yearStart = new DateTime(now.Year, 1, 1);
            var monthlySales = await _context.Sales
                .AsNoTracking()
                .Where(s => s.Date >= yearStart && s.Date.Year == now.Year)
                .GroupBy(s => s.Date.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(s => s.TotalAmount) })
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalMedicines = await _context.Medicines.CountAsync(),
                AvailableMedicines = await _context.Medicines.CountAsync(m => m.StockQuantity > 0),
                LowStockCount = await _context.Medicines.CountAsync(m => m.StockQuantity <= m.MinimumStock),
                Revenue = await _context.Sales.SumAsync(s => (decimal?)s.TotalAmount) ?? 0,
                UnreadNotifications = await _context.Notifications.CountAsync(n => !n.IsRead),
                UnreadMessages = await _context.ChatMessages.CountAsync(m => !m.IsRead),
                MonthlySales = Enumerable.Range(1, 12)
                    .Select(month => new DashboardMonthlySales
                    {
                        Month = new DateTime(now.Year, month, 1).ToString("MMM"),
                        Total = monthlySales.FirstOrDefault(s => s.Month == month)?.Total ?? 0
                    })
                    .ToList(),
                CategoryCounts = await _context.Categories
                    .AsNoTracking()
                    .Select(category => new DashboardCategoryCount
                    {
                        Category = category.Name,
                        Count = _context.Medicines.Count(m => m.CategoryId == category.Id)
                    })
                    .Where(category => category.Count > 0)
                    .ToListAsync(),
                LatestSales = await _context.Sales
                    .AsNoTracking()
                    .Include(s => s.Customer)
                    .OrderByDescending(s => s.Date)
                    .Take(5)
                    .Select(s => new DashboardSaleRow
                    {
                        InvoiceId = s.Id,
                        CustomerName = s.Customer != null ? s.Customer.Name : "عميل نقدي",
                        Total = s.TotalAmount,
                        Date = s.Date
                    })
                    .ToListAsync(),
                LowStockMedicines = await _context.Medicines
                    .AsNoTracking()
                    .Where(m => m.StockQuantity <= m.MinimumStock)
                    .OrderBy(m => m.StockQuantity)
                    .Take(5)
                    .ToListAsync(),
                Notifications = await _context.Notifications
                    .AsNoTracking()
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(5)
                    .ToListAsync(),
                Messages = await _context.ChatMessages
                    .AsNoTracking()
                    .OrderByDescending(m => m.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return BadRequest();

            var chatMessage = new ChatMessage
            {
                SenderName = User.Identity?.Name ?? "Admin",
                Message = message.Trim(),
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("MessageReceived", new
            {
                chatMessage.Id,
                chatMessage.SenderName,
                chatMessage.Message,
                CreatedAt = chatMessage.CreatedAt.ToString("g")
            });

            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationsRead()
        {
            await _context.Notifications
                .Where(n => !n.IsRead)
                .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.IsRead, true));

            await _hubContext.Clients.All.SendAsync("NotificationsRead");

            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkMessagesRead()
        {
            await _context.ChatMessages
                .Where(m => !m.IsRead)
                .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.IsRead, true));

            await _hubContext.Clients.All.SendAsync("MessagesRead");

            return Ok();
        }

        private async Task CreateMissingLowStockNotificationsAsync()
        {
            var lowStockMedicines = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.StockQuantity <= m.MinimumStock)
                .OrderBy(m => m.StockQuantity)
                .ToListAsync();

            foreach (var medicine in lowStockMedicines)
            {
                var title = "مخزون منخفض";
                var message = $"{medicine.Name} متبقي {medicine.StockQuantity} قطعة.";

                var exists = await _context.Notifications.AnyAsync(n =>
                    n.Title == title &&
                    n.Message == message &&
                    !n.IsRead);

                if (exists)
                    continue;

                _context.Notifications.Add(new Notifications
                {
                    Title = title,
                    Message = message,
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            await _context.SaveChangesAsync();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

