using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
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
        // REGISTER - STEP 1 (NHẬP THÔNG TIN)
        // =========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string fullName, string email, string password)
        {
            // ===== VALIDATE =====
            if (string.IsNullOrWhiteSpace(fullName))
            {
                ViewBag.Error = "Họ và tên không được để trống";
                return View();
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Email không được để trống";
                return View();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Mật khẩu không được để trống";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự";
                return View();
            }

            if (_db.Customers.Any(c => c.Email == email))
            {
                ViewBag.Error = "Email đã được sử dụng";
                return View();
            }

            // ===== TẠO OTP =====
            var otp = new Random().Next(100000, 999999).ToString();

            // ===== LƯU SESSION TẠM =====
            HttpContext.Session.SetString("REG_FULLNAME", fullName);
            HttpContext.Session.SetString("REG_EMAIL", email);
            HttpContext.Session.SetString("REG_PASSWORD", HashPassword(password));
            HttpContext.Session.SetString("REG_OTP", otp);
            HttpContext.Session.SetString("REG_TIME", DateTime.Now.ToString());

            // ===== GỬI OTP =====
            SendOtpEmail(email, otp);

            return RedirectToAction("VerifyRegisterOtp");
        }

        // =========================
        // REGISTER - STEP 2 (XÁC THỰC OTP)
        // =========================
        [HttpGet]
        public IActionResult VerifyRegisterOtp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyRegisterOtp(string otp)
        {
            var sessionOtp = HttpContext.Session.GetString("REG_OTP");
            var email = HttpContext.Session.GetString("REG_EMAIL");

            if (sessionOtp == null || email == null)
            {
                ViewBag.Error = "Phiên đăng ký đã hết hạn. Vui lòng đăng ký lại!";
                return View();
            }

            if (otp != sessionOtp)
            {
                ViewBag.Error = "Mã OTP không đúng!";
                return View();
            }

            // ===== TẠO USER SAU KHI OTP ĐÚNG =====
            var customer = new Customer
            {
                FullName = HttpContext.Session.GetString("REG_FULLNAME")!,
                Email = email,
                PasswordHash = HttpContext.Session.GetString("REG_PASSWORD")!,
                Role = "User",
                IsActive = true
            };

            _db.Customers.Add(customer);
            _db.SaveChanges();

            // ===== CLEAR SESSION =====
            HttpContext.Session.Remove("REG_FULLNAME");
            HttpContext.Session.Remove("REG_EMAIL");
            HttpContext.Session.Remove("REG_PASSWORD");
            HttpContext.Session.Remove("REG_OTP");
            HttpContext.Session.Remove("REG_TIME");

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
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
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ email và mật khẩu";
                return View();
            }

            string hashed = HashPassword(password);

            // ⭐ CHECK IsActive
            var user = _db.Customers.FirstOrDefault(c =>
                c.Email == email &&
                c.PasswordHash == hashed &&
                c.IsActive == true
            );

            if (user == null)
            {
                ViewBag.Error = "Tài khoản không tồn tại hoặc đã bị khóa";
                return View();
            }

            // Lưu session
            HttpContext.Session.SetInt32("CustomerId", user.CustomerId);
            HttpContext.Session.SetString("CustomerName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            // Điều hướng theo role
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
        // SEND OTP EMAIL
        // =========================
        private void SendOtpEmail(string toEmail, string otp)
        {
            var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(
                    "hienmtthe180121@fpt.edu.vn",
                    "tkbu bryg fqma rris"
                ),
                EnableSsl = true
            };

            var mail = new MailMessage(
                "hoangplam03@gmail.com",
                toEmail,
                "WebShop - Xác thực đăng ký",
                $"Mã OTP của bạn là: {otp}\nHiệu lực trong 5 phút."
            );

            smtp.Send(mail);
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
