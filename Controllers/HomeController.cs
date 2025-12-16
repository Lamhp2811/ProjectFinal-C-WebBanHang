using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;

namespace WebShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly WebShopContext _db;

        public HomeController(WebShopContext db)
        {
            _db = db;
        }

        // Trang chủ + tìm kiếm theo tên và danh mục
        public IActionResult Index(string keyword, int categoryId, int page = 1, int pageSize = 6)
        {
            // Query cơ bản
            var query = _db.Products
                           .Include(p => p.Category)
                           .AsQueryable();

            // Tìm theo tên sản phẩm
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.ProductName.Contains(keyword));
            }

            // Tìm theo danh mục
            if (categoryId > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            int totalItems = query.Count();

            var products = query
                .OrderBy(p => p.ProductId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Đẩy danh mục ra View (dropdown)
            ViewBag.Categories = _db.Categories.ToList();

            // thong tin phan trang
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;

            // Giữ lại dữ liệu filter khi chuyển trang
            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;

            // Trả về danh sách sản phẩm sau khi lọc
            return View(query.ToList());
        }
    }
}
