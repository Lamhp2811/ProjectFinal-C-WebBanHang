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

        // Danh sách đơn hàng
        public IActionResult Index()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var orders = _db.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // Chi tiết đơn hàng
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

        // Cập nhật trạng thái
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
