using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AuditLogsController : Controller
    {
        private readonly PharmacyDbContext _context;

        public AuditLogsController(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string action = "", string table = "")
        {
            IQueryable<AuditLog> query = _context.AuditLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(a => a.Action == action);

            if (!string.IsNullOrWhiteSpace(table))
                query = query.Where(a => a.TableName == table);

            var logs = await query.OrderByDescending(a => a.Timestamp).ToListAsync();

            ViewData["Tables"] = await _context.AuditLogs
                .AsNoTracking()
                .Select(a => a.TableName)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();
            ViewData["Action"] = action;
            ViewData["Table"] = table;

            return View(logs);
        }
    }
}
