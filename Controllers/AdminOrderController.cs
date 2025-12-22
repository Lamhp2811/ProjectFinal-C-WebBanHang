using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;

namespace WebShop.Controllers
{
    public class AdminOrderController : Controller
    {
        private readonly WebShopContext _db;

        public AdminOrderController(WebShopContext db)
        {
            _db = db;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // ===================== LIST + FILTER + PAGING =====================
        public IActionResult Index(
            string? searchName,
            DateTime? dateFrom,
            DateTime? dateTo,
            string? status,
            int page = 1)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            int pageSize = 5;

            var query = _db.Orders
                .Include(o => o.Customer)
                .AsQueryable();

            // Search customer name
            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(o => o.Customer.FullName.Contains(searchName));
            }

            // Date from
            if (dateFrom.HasValue)
            {
                query = query.Where(o => o.OrderDate >= dateFrom.Value);
            }

            // Date to (add 1 day to include full day)
            if (dateTo.HasValue)
            {
                var endDate = dateTo.Value.AddDays(1);
                query = query.Where(o => o.OrderDate < endDate);
            }

            // Filter status
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            // Total records after filter
            int totalItems = query.Count();

            // Paging
            var orders = query
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Send filter values back to view
            ViewBag.SearchName = searchName;
            ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            ViewBag.StatusList = new List<string> { "Pending", "Completed", "Canceled" };

            return View(orders);
        }

        // ===================== ORDER DETAIL =====================
        public IActionResult Detail(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var order = _db.Orders
                .Include(o => o.Customer)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null) return NotFound();

            var items = _db.OrderItems
                .Include(i => i.Product)
                .Where(i => i.OrderId == id)
                .ToList();

            ViewBag.Order = order;
            return View(items);
        }

        // ===================== UPDATE STATUS =====================
        [HttpPost]
        public IActionResult UpdateStatus(int orderId, string status)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var order = _db.Orders.Find(orderId);
            if (order == null) return NotFound();

            order.Status = status;
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
