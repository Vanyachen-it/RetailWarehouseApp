using HelpDeskApp.Data;
using HelpDeskApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, int? categoryId, bool onlyLowStock = false)
        {
            var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchString) || p.Sku.Contains(searchString));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            if (onlyLowStock)
            {
                productsQuery = productsQuery.Where(p => p.Quantity <= p.MinQuantity);
            }

            var allProducts = await _context.Products.ToListAsync();
            ViewBag.TotalPositions = allProducts.Count;
            ViewBag.TotalItems = allProducts.Sum(p => p.Quantity);
            ViewBag.TotalValue = allProducts.Sum(p => p.Price * p.Quantity);
            ViewBag.LowStockCount = allProducts.Count(p => p.Quantity <= p.MinQuantity);

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", categoryId);
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.OnlyLowStock = onlyLowStock;

            var products = await productsQuery.OrderBy(p => p.Name).ToListAsync();
            return View(products);
        }

        [Authorize]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.UpdatedAt = DateTime.Now;
                product.UpdatedBy = User.Identity?.Name ?? "Кладовщик";

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int id, int delta)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                product.Quantity = Math.Max(0, product.Quantity + delta);
                product.UpdatedAt = DateTime.Now;
                product.UpdatedBy = User.Identity?.Name ?? "Кладовщик";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize]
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
