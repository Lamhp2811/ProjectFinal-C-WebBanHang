using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;

namespace WebShop.Controllers
{
    public class AdminCustomerController : Controller
    {
        private readonly WebShopContext _db;

        public AdminCustomerController(WebShopContext db)
        {
            _db = db;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // Danh sách khách hàng
        public IActionResult Index()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var customers = _db.Customers
                .OrderByDescending(c => c.CustomerId)
                .ToList();

            return View(customers);
        }

        // Chi tiết khách hàng
        public IActionResult Detail(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var customer = _db.Customers
                .Include(c => c.Orders)
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        // Khoá / Mở khoá tài khoản
        public IActionResult ToggleStatus(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var customer = _db.Customers.Find(id);
            if (customer == null) return NotFound();

            // Không cho tự khoá admin
            if (customer.Role == "Admin")
                return RedirectToAction("Index");

            customer.IsActive = !customer.IsActive;
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
