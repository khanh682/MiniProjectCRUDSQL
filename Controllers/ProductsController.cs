using MiniProjectSQL.Data;
using MiniProjectSQL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace MiniProjectSQL.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }
        // danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if(ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(product);

        }
        public async Task<IActionResult> Details(int? id)
        {
            // Kiểm tra id có binding được không
            if (id == null)
            {
                return Content("LỖI: id == null - URL không có id");
            }

            // In ra console để xem action có chạy không
            System.Diagnostics.Debug.WriteLine($"=== DETAILS ACTION ĐƯỢC GỌI - Id = {id} ===");
            Console.WriteLine($"=== DETAILS ACTION ĐƯỢC GỌI - Id = {id} ===");

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                System.Diagnostics.Debug.WriteLine($"Không tìm thấy sản phẩm Id = {id}");
                return Content($"Không tìm thấy sản phẩm có ID = {id}. Dữ liệu có trong SQL nhưng EF không thấy?");
            }

            System.Diagnostics.Debug.WriteLine($"Tìm thấy sản phẩm: {product.Id} - {product.Name}");
            return View(product);
        }
        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);

            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));

        }
    }
}
