using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;
using WebShop.Models;

namespace WebShop.Controllers
{
    public class AdminProductController : Controller
    {
        private readonly WebShopContext _db;

        public AdminProductController(WebShopContext db)
        {
            _db = db;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // ================= LIST =================
        public IActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Customer");

            var products = _db.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.ProductId)
                .ToList();

            return View(products);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Customer");

            ViewBag.Categories = _db.Categories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product model, IFormFile imageFile)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            ModelState.Remove("Category");
            ModelState.Remove("OrderItems");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Error = "Dữ liệu không hợp lệ!";
                return View(model);
            }

            if (imageFile == null || imageFile.Length == 0)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Error = "Vui lòng chọn ảnh sản phẩm!";
                return View(model);
            }

            try
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/img",
                    fileName
                );

                using var stream = new FileStream(path, FileMode.Create);
                imageFile.CopyTo(stream);

                model.ImageUrl = "/img/" + fileName;
                model.IsActive = true;

                _db.Products.Add(model);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Error = "Không thể thêm sản phẩm: " + ex.Message;
                return View(model);
            }
        }



        // ================= EDIT =================
        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Customer");

            var product = _db.Products.Find(id);
            if (product == null) return NotFound();

            ViewBag.Categories = _db.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product model, IFormFile imageFile)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Customer");

            // 🔥 FIX LỖI MODELSTATE DO NAVIGATION PROPERTY
            ModelState.Remove("Category");
            ModelState.Remove("OrderItems");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Error = "Dữ liệu không hợp lệ!";
                return View(model);
            }

            try
            {
                var product = _db.Products.Find(model.ProductId);
                if (product == null)
                {
                    ViewBag.Categories = _db.Categories.ToList();
                    ViewBag.Error = "Sản phẩm không tồn tại!";
                    return View(model);
                }

                // Cập nhật thông tin
                product.ProductName = model.ProductName;
                product.Price = model.Price;
                product.Quantity = model.Quantity;
                product.Description = model.Description;
                product.CategoryId = model.CategoryId;
                product.IsActive = model.IsActive;

                // Nếu có upload ảnh mới
                if (imageFile != null && imageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    string path = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/img",
                        fileName
                    );

                    using var stream = new FileStream(path, FileMode.Create);
                    imageFile.CopyTo(stream);

                    product.ImageUrl = "/img/" + fileName;
                }

                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Categories = _db.Categories.ToList();
                ViewBag.Error = "Không thể cập nhật sản phẩm: " + ex.Message;
                return View(model);
            }
        }



        // ================= TOGGLE ACTIVE =================
        public IActionResult ToggleStatus(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Customer");

            var product = _db.Products.Find(id);
            if (product == null) return NotFound();

            product.IsActive = !product.IsActive;
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
