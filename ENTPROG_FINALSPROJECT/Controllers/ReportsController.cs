using AniLink.Data;
using AniLink.Models;
using AniLink.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AniLink.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // Farmer Sales Report
        public async Task<IActionResult> FarmerSales()
        {
            var report = await _context.Orders
                .Include(o => o.Product)
                    .ThenInclude(p => p.Farmer)
                .GroupBy(o => o.Product.Farmer.Name)
                .Select(g => new FarmerSalesReport
                {
                    FarmerName = g.Key,
                    TotalSales = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderByDescending(r => r.TotalSales)
                .ToListAsync();

            return View(report);
        }

        // Top Couriers Performance Report
        public async Task<IActionResult> TopCouriers()
        {
            var report = await _context.Orders
                .Include(o => o.Courier)
                .Where(o => o.Status == "Delivered" &&
                            o.Courier != null &&
                            o.DeliveryDate != null &&
                            o.OrderDate != null)
                .GroupBy(o => new
                {
                    o.Courier.CourierID,
                    o.Courier.Name
                })
                .Select(g => new CourierPerformanceReport
                {
                    CourierId = g.Key.CourierID,
                    CourierName = g.Key.Name,
                    DeliveryCount = g.Count(),
                    AverageDeliveryHours = g.Average(o =>
                        EF.Functions.DateDiffHour(o.OrderDate, o.DeliveryDate)) ?? 0,
                    FastestDelivery = g.Min(o =>
                        EF.Functions.DateDiffHour(o.OrderDate, o.DeliveryDate)) ?? 0,
                    SlowestDelivery = g.Max(o =>
                        EF.Functions.DateDiffHour(o.OrderDate, o.DeliveryDate)) ?? 0
                })
                .OrderByDescending(r => r.DeliveryCount)
                .Take(10)
                .ToListAsync();

            return View(report);
        }

        // Top Products Report
        public async Task<IActionResult> TopProducts()
        {
            var report = await _context.Orders
                .Include(o => o.Product)
                    .ThenInclude(p => p.Farmer)
                .GroupBy(o => new
                {
                    o.Product.ProductID,
                    o.Product.Variety,
                    FarmerName = o.Product.Farmer.Name
                })
                .Select(g => new TopProductsReport
                {
                    ProductName = g.Key.Variety,
                    FarmerName = g.Key.FarmerName,
                    QuantitySold = g.Sum(o => o.QuantityOrdered),
                    TotalSales = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(r => r.QuantitySold)
                .Take(10)
                .ToListAsync();

            return View(report);
        }
    }
}
