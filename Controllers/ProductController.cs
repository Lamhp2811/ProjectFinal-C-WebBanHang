using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;

namespace WebShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly WebShopContext _db;

        public ProductController(WebShopContext db)
        {
            _db = db;
        }

        // Chi tiết sản phẩm
        public IActionResult Detail(int id)
        {
            var product = _db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
