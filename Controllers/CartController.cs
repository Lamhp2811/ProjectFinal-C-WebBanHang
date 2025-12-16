using Microsoft.AspNetCore.Mvc;
using WebShop.Data;
using WebShop.Models;
using System.Text.Json;

namespace WebShop.Controllers
{
    public class CartController : Controller
    {
        private readonly WebShopContext _db;

        public CartController(WebShopContext db)
        {
            _db = db;
        }

        // Lấy giỏ hàng từ session
        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString("CART");
            if (json != null)
                return JsonSerializer.Deserialize<List<CartItem>>(json)!;

            return new List<CartItem>();
        }

        // Lưu giỏ hàng vào session
        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                "CART",
                JsonSerializer.Serialize(cart)
            );
        }

        // =========================
        // XEM GIỎ HÀNG
        // =========================
        public IActionResult Index()
        {
            return View(GetCart());
        }

        // =========================
        // THÊM SẢN PHẨM
        // =========================
        public IActionResult Add(int id)
        {
            // ❌ CHƯA LOGIN
            if (HttpContext.Session.GetInt32("CustomerId") == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ hàng!";
                return RedirectToAction("Login", "Customer");
            }

            var product = _db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return RedirectToAction("Index", "Home");

            var cart = GetCart();

            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }


        // =========================
        // CẬP NHẬT SỐ LƯỢNG
        // =========================
        [HttpPost]
        public IActionResult Update(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                // Lấy sản phẩm từ DB để kiểm tra tồn kho
                var product = _db.Products.FirstOrDefault(p => p.ProductId == id);

                if (product == null)
                {
                    TempData["Error"] = "Sản phẩm không tồn tại!";
                    return RedirectToAction("Index");
                }

                //  Số lượng vượt quá tồn kho
                if (quantity > product.Quantity)
                {
                    TempData["Error"] =
                        $"Số lượng trong kho chỉ còn {product.Quantity}, không thể đặt {quantity} sản phẩm!";

                    return RedirectToAction("Index");
                }

                //  Không cho số lượng <= 0
                if (quantity <= 0)
                {
                    TempData["Error"] = "Số lượng phải lớn hơn 0!";
                    return RedirectToAction("Index");
                }

                //  Hợp lệ → cập nhật
                item.Quantity = quantity;
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }


        // =========================
        // XÓA SẢN PHẨM
        // =========================
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == id);
            SaveCart(cart);

            return RedirectToAction("Index");
        }
    }
}
