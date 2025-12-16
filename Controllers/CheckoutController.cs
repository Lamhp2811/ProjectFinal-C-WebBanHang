using Microsoft.AspNetCore.Mvc;
using WebShop.Data;
using WebShop.Models;
using System.Text.Json;

namespace WebShop.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly WebShopContext _db;

        public CheckoutController(WebShopContext db)
        {
            _db = db;
        }

        // Lấy giỏ hàng từ session
        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString("CART");
            return json == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }

        // =========================
        // HIỂN THỊ TRANG THANH TOÁN
        // =========================
        public IActionResult Index()
        {
            // ❌ Chưa login
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            return View(cart);
        }

        // =========================
        // XỬ LÝ THANH TOÁN
        // =========================
        [HttpPost]
        public IActionResult PlaceOrder()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            // =========================
            // KIỂM TRA TỒN KHO TRƯỚC
            // =========================
            foreach (var item in cart)
            {
                var product = _db.Products.FirstOrDefault(p => p.ProductId == item.ProductId);

                if (product == null)
                {
                    TempData["Error"] = "Có sản phẩm không tồn tại trong hệ thống!";
                    return RedirectToAction("Index", "Cart");
                }

                if (item.Quantity > product.Quantity)
                {
                    TempData["Error"] =
                        $"Sản phẩm \"{product.ProductName}\" chỉ còn {product.Quantity} trong kho!";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // =========================
            // TẠO ĐƠN HÀNG
            // =========================
            var order = new Order
            {
                CustomerId = customerId.Value,
                OrderDate = DateTime.Now,
                Total = cart.Sum(c => c.Total),
                Status = "Pending"
            };

            _db.Orders.Add(order);
            _db.SaveChanges(); // để lấy OrderId

            // =========================
            // TẠO ORDER ITEM + TRỪ KHO
            // =========================
            foreach (var item in cart)
            {
                var product = _db.Products.First(p => p.ProductId == item.ProductId);

                // ➖ TRỪ TỒN KHO
                product.Quantity -= item.Quantity;

                _db.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _db.SaveChanges();

            // =========================
            // XÓA GIỎ HÀNG
            // =========================
            HttpContext.Session.Remove("CART");

            return RedirectToAction("Success");
        }


        // =========================
        // TRANG THÀNH CÔNG
        // =========================
        public IActionResult Success()
        {
            return View();
        }
    }
}
