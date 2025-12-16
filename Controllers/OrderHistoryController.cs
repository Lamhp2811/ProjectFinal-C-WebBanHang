using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;

namespace WebShop.Controllers
{
    public class OrderHistoryController : Controller
    {
        private readonly WebShopContext _db;

        public OrderHistoryController(WebShopContext db)
        {
            _db = db;
        }

        // =========================
        // DANH SÁCH ĐƠN HÀNG
        // =========================
        public IActionResult Index()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var orders = _db.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // =========================
        // CHI TIẾT ĐƠN HÀNG
        // =========================
        public IActionResult Detail(int id)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var order = _db.Orders
                .FirstOrDefault(o => o.OrderId == id && o.CustomerId == customerId);

            if (order == null)
                return NotFound();

            var items = _db.OrderItems
                .Include(i => i.Product)
                .Where(i => i.OrderId == id)
                .ToList();

            ViewBag.Order = order;
            return View(items);
        }
    }
}
