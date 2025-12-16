using Microsoft.AspNetCore.Mvc;
using WebShop.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace WebShop.Controllers
{
    public class ForgotPasswordController : Controller
    {
        private readonly WebShopContext _db;

        public ForgotPasswordController(WebShopContext db)
        {
            _db = db;
        }

        // =========================
        // NHẬP EMAIL
        // =========================
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string email)
        {
            var user = _db.Customers.FirstOrDefault(c => c.Email == email);
            if (user == null)
            {
                ViewBag.Error = "Email không tồn tại!";
                return View();
            }

            // Tạo OTP 6 số
            var otp = new Random().Next(100000, 999999).ToString();

            // Lưu session
            HttpContext.Session.SetString("RESET_EMAIL", email);
            HttpContext.Session.SetString("RESET_OTP", otp);
            HttpContext.Session.SetString("RESET_TIME", DateTime.Now.ToString());

            SendOtpEmail(email, otp);

            return RedirectToAction("Verify");
        }

        // =========================
        // XÁC NHẬN OTP + ĐỔI MK
        // =========================
        [HttpGet]
        public IActionResult Verify()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Verify(string otp, string newPassword, string confirmPassword)
        {
            var sessionOtp = HttpContext.Session.GetString("RESET_OTP");
            var email = HttpContext.Session.GetString("RESET_EMAIL");

            if (sessionOtp == null || email == null)
            {
                ViewBag.Error = "Phiên làm việc hết hạn!";
                return View();
            }

            if (otp != sessionOtp)
            {
                ViewBag.Error = "OTP không đúng!";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            var user = _db.Customers.First(c => c.Email == email);
            user.PasswordHash = HashPassword(newPassword);

            _db.SaveChanges();

            // Clear session
            HttpContext.Session.Remove("RESET_OTP");
            HttpContext.Session.Remove("RESET_EMAIL");

            return RedirectToAction("Login", "Customer");
        }

        // =========================
        // GỬI MAIL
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
                "your_email@gmail.com",
                toEmail,
                "WebShop - Mã OTP đặt lại mật khẩu",
                $"Mã OTP của bạn là: {otp}\nCó hiệu lực trong 5 phút."
            );

            smtp.Send(mail);
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
