using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using WebShop.Data;
using WebShop.Models;

namespace WebShop.Controllers
{
    public class CustomerController : Controller
    {
        private readonly WebShopContext _db;

        public CustomerController(WebShopContext db)
        {
            _db = db;
        }

        // =========================
        // REGISTER
        // =========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Customer model, string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Mật khẩu không được để trống";
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Dữ liệu không hợp lệ";
                return View(model);
            }

            
            if (_db.Customers.Any(c => c.Email == model.Email))
            {
                ViewBag.Error = "Email đã được sử dụng";
                return View(model);
            }

            model.PasswordHash = HashPassword(password);

            _db.Customers.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }



        // =========================
        // LOGIN
        // =========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            string hashed = HashPassword(password);

            var user = _db.Customers
                .FirstOrDefault(c => c.Email == email && c.PasswordHash == hashed);

            if (user == null)
            {
                ViewBag.Error = "Sai email hoặc mật khẩu!";
                return View();
            }

            // Lưu session
            HttpContext.Session.SetInt32("CustomerId", user.CustomerId);
            HttpContext.Session.SetString("CustomerName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            
            if (user.Role == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Index", "Home");
        }


        // =========================
        // LOGOUT
        // =========================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // =========================
        // HASH PASSWORD
        // =========================
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}
