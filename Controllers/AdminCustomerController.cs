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

        // ====================== LIST + FILTER + PAGING ======================
        public IActionResult Index(
            string? searchName,
            string? email,
            string? role,
            bool? isActive,
            int page = 1)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            int pageSize = 5;

            var query = _db.Customers.AsQueryable();

            // Filter by name (contains)
            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(c => c.FullName.Contains(searchName));
            }

            // Filter by email
            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(c => c.Email.Contains(email));
            }

            // Filter by role
            if (!string.IsNullOrEmpty(role))
            {
                query = query.Where(c => c.Role == role);
            }

            // Filter by status
            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            // Total after filter
            int totalItems = query.Count();

            // Paging
            var customers = query
                .OrderByDescending(c => c.CustomerId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Send filter back to view
            ViewBag.SearchName = searchName;
            ViewBag.Email = email;
            ViewBag.Role = role;
            ViewBag.IsActive = isActive;

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            ViewBag.RoleList = new List<string> { "Admin", "User" };
            ViewBag.StatusList = new List<bool?> { true, false };

            return View(customers);
        }

        // ====================== DETAIL ======================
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

        // ====================== TOGGLE ACTIVE ======================
        public IActionResult ToggleStatus(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            var customer = _db.Customers.Find(id);
            if (customer == null) return NotFound();

            // prevent disabling admin account
            if (customer.Role == "Admin")
                return RedirectToAction("Index");

            customer.IsActive = !customer.IsActive;
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
