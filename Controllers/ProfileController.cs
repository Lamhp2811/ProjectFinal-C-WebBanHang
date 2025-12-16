using Microsoft.AspNetCore.Mvc;
using WebShop.Data;
using System.Security.Cryptography;
using System.Text;

namespace WebShop.Controllers
{
    public class ProfileController : Controller
    {
        private readonly WebShopContext _db;

        public ProfileController(WebShopContext db)
        {
            _db = db;
        }

        // =========================
        // VIEW PROFILE
        // =========================
        public IActionResult Index()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var user = _db.Customers.Find(customerId.Value);
            return View(user);
        }

        // =========================
        // UPDATE BASIC INFO
        // =========================
        [HttpPost]
        public IActionResult Update(string fullName, string phone)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var user = _db.Customers.Find(customerId.Value);
            if (user == null)
                return RedirectToAction("Login", "Customer");

            user.FullName = fullName;
            user.Phone = phone;

            _db.SaveChanges();

            // cập nhật lại session
            HttpContext.Session.SetString("CustomerName", user.FullName);

            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Index");
        }

        // =========================
        // VIEW CHANGE PASSWORD
        // =========================
        public IActionResult ChangePassword()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            return View();
        }

        // =========================
        // POST CHANGE PASSWORD
        // =========================
        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var user = _db.Customers.Find(customerId.Value);
            if (user == null)
                return RedirectToAction("Login", "Customer");

            //  Kiểm tra mật khẩu cũ
            if (user.PasswordHash != HashPassword(oldPassword))
            {
                TempData["Error"] = "Mật khẩu cũ không đúng!";
                return RedirectToAction("ChangePassword");
            }

            //  Kiểm tra xác nhận mật khẩu
            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Xác nhận mật khẩu không khớp!";
                return RedirectToAction("ChangePassword");
            }

            //  (Optional) kiểm tra độ dài
            if (newPassword.Length < 6)
            {
                TempData["Error"] = "Mật khẩu phải có ít nhất 6 ký tự!";
                return RedirectToAction("ChangePassword");
            }

            
            user.PasswordHash = HashPassword(newPassword);
            _db.SaveChanges();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Index");
        }


        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
