using CRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CRM.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Thống kê khách hàng theo tháng (6 tháng gần nhất)
            var customerData = await _context.Customers
                .GroupBy(c => new { c.CreatedDate.Month, c.CreatedDate.Year })
                .Select(g => new { Month = g.Key.Month, Count = g.Count() })
                .OrderBy(g => g.Month)
                .ToListAsync();

            // 2. Thống kê doanh thu từ các cơ hội (Cột Value trong bảng Opportunities)
            var revenueData = await _context.Opportunities
    .GroupBy(o => new { o.CreatedDate.Month, o.CreatedDate.Year }) // Group theo cả tháng và năm
    .Select(g => new {  
        Month = g.Key.Month,
        Total = g.Sum(x => (double)x.Value) // Ép kiểu về double để Sum dễ hơn nếu Value là decimal
    })
    .OrderBy(g => g.Month)
    .ToListAsync();
            var sourceData = await _context.Customers
        .GroupBy(c => c.Source)
        .Select(g => new {
            SourceName = g.Key ?? "Chưa xác định",
            Count = g.Count()
        })
        .ToListAsync();

            ViewBag.SourceLabels = sourceData.Select(x => x.SourceName).ToList();
            ViewBag.SourceCounts = sourceData.Select(x => x.Count).ToList();    

            ViewBag.CustomerLabels = customerData.Select(x => "Tháng " + x.Month).ToList();
            ViewBag.CustomerCounts = customerData.Select(x => x.Count).ToList();
            ViewBag.TotalCustomers = customerData.Sum(x => x.Count);

            ViewBag.RevenueLabels = revenueData.Select(x => "Tháng " + x.Month).ToList();
            ViewBag.RevenueValues = revenueData.Select(x => x.Total).ToList();
            ViewBag.TotalRevenue = revenueData.Sum(x => x.Total);

            return View();
        }
    }
}