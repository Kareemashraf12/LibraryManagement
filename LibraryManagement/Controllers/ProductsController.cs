using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LibraryManagement.Controllers
{
    public class ProductsController : Controller
    {
        private readonly LibraryContext _context;

        public ProductsController(LibraryContext context)
        {
            _context = context;
        }

        // =======================
        // Show active products
        // =======================
        public IActionResult Index()
        {
            var products = _context.Products.Where(p => !p.IsDeleted).ToList();
            return View(products);
        }

        // =======================
        // Show deleted products
        // =======================
        public IActionResult Deleted()
        {
            var products = _context.Products.Where(p => p.IsDeleted).ToList();
            return View(products);
        }

        // =======================
        // Create GET
        // =======================
        public IActionResult Create() => View();

        // =======================
        // Create POST
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            // Prevent duplicate
            var exists = _context.Products.Any(p => !p.IsDeleted &&
                p.Name.ToLower() == product.Name.ToLower() &&
                p.Category.ToLower() == product.Category.ToLower());

            if (exists)
            {
                ModelState.AddModelError("", "المنتج موجود بالفعل");
                return View(product);
            }

            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // =======================
        // Edit GET
        // =======================
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // =======================
        // Edit POST
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            _context.Products.Update(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // =======================
        // Soft Delete
        // =======================
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            product.IsDeleted = true;
            _context.Products.Update(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // =======================
        // Restore deleted product
        // =======================
        public IActionResult Restore(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            // Check quantity before restore
            if (product.Quantity == 0)
            {
                TempData["RestoreError"] = "لا يمكن استرجاع المنتج، الكمية صفر. يرجى تعديل الكمية أولاً.";
                return RedirectToAction(nameof(Deleted));
            }

            product.IsDeleted = false;
            _context.Products.Update(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Deleted));
        }

        // =======================
        // Adjust Product Quantity (GET)
        // =======================
        public IActionResult AdjustQuantity(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // =======================
        // Adjust Product Quantity (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdjustQuantity(int productId, int amount, string actionType)
        {
            var product = _context.Products.Find(productId);
            if (product == null) return NotFound();

            if (actionType == "Sell")
            {
                if (amount > product.Quantity)
                {
                    ModelState.AddModelError("", "لا يمكن بيع كمية أكبر من الموجود في المخزون.");
                    return View(product);
                }
                product.Quantity -= amount;
            }
            else if (actionType == "Add")
            {
                product.Quantity += amount;
            }

            _context.Products.Update(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

    }
}
