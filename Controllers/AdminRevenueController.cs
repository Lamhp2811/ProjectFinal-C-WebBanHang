using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;

namespace WebShop.Controllers
{
    public class AdminRevenueController : Controller
    {
        private readonly WebShopContext _db;

        public AdminRevenueController(WebShopContext db)
        {
            _db = db;
        }

        // =========================
        // DASHBOARD DOANH THU
        // =========================
        public IActionResult Index(DateTime? fromDate, DateTime? toDate)
        {
            var orders = _db.Orders
                .Include(o => o.Customer)
                .Where(o => o.Status == "Completed");

            if (fromDate.HasValue)
                orders = orders.Where(o => o.OrderDate >= fromDate.Value);

            if (toDate.HasValue)
                orders = orders.Where(o => o.OrderDate <= toDate.Value);

            var orderList = orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            ViewBag.TotalRevenue = orderList.Sum(o => o.Total);
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View(orderList);
        }
    }
}
