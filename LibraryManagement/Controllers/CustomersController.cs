using LibraryManagement.Models;
using LibraryManagement.ViewModels;

using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class CustomersController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IWebHostEnvironment _env;

        public CustomersController(LibraryContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // =======================
        // Active Customers
        // =======================
        public IActionResult Index()
        {
            var customers = _context.Customers
                .Where(c => !c.IsDeleted)
                .ToList();

            return View(customers);
        }

        // =======================
        // Archived Customers
        // =======================
        public IActionResult Deleted()
        {
            var customers = _context.Customers
                .Where(c => c.IsDeleted)
                .ToList();

            return View(customers);
        }

        // =======================
        // Customer Details
        // =======================
        public IActionResult Details(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
                return NotFound();

            var transactions = _context.CustomerTransactions
                .Where(t => t.CustomerId == id)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();

            var vm = new CustomerDetailsViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                TotalDebt = customer.TotalDebt,
                ImagePath = customer.ImagePath, 
                Transactions = transactions
            };

            return View(vm);
        }

        // =======================
        // Create Customer (GET)
        // =======================
        public IActionResult Create()
        {
            return View();
        }

        // =======================
        // Create Customer (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer customer, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
                return View(customer);

            // Handle optional image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var folder = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var path = Path.Combine(folder, fileName);
                using var stream = new FileStream(path, FileMode.Create);
                imageFile.CopyTo(stream);

                customer.ImagePath = "/images/" + fileName;
            }

            // Auto archive if debt is zero
            customer.IsDeleted = customer.TotalDebt == 0;

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // =======================
        // Adjust Debt (GET)
        // =======================
        public IActionResult AdjustDebt(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // =======================
        // Adjust Debt (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdjustDebt(
            int customerId,
            decimal amount,
            string transactionType,
            string? note)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer == null)
                return NotFound();

            // Prevent negative debt
            if (transactionType == "Decrease" && amount > customer.TotalDebt)
            {
                ModelState.AddModelError("", "Amount cannot exceed current debt.");
                return View(customer);
            }

            // Apply debt update
            if (transactionType == "Increase")
                customer.TotalDebt += amount;
            else if (transactionType == "Decrease")
                customer.TotalDebt -= amount;

            // Save transaction
            var transaction = new CustomerTransaction
            {
                CustomerId = customer.Id,
                Amount = amount,
                TransactionType = transactionType,
                Note = note,
                TransactionDate = DateTime.Now
            };

            _context.CustomerTransactions.Add(transaction);

            // Restore customer if debt becomes positive
            if (customer.TotalDebt > 0)
                customer.IsDeleted = false;

            // Auto archive when fully paid
            if (customer.TotalDebt == 0)
                customer.IsDeleted = true;

            _context.SaveChanges();

            return RedirectToAction(nameof(Details), new { id = customer.Id });
        }

        // =======================
        // Transactions History
        // =======================
        public IActionResult Transactions(int customerId)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == customerId);

            if (customer == null)
                return NotFound();

            var transactions = _context.CustomerTransactions
                .Where(t => t.CustomerId == customerId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();

            var vm = new CustomerTransactionsViewModel
            {
                Customer = customer,
                Transactions = transactions
            };

            return View(vm);
        }

        // =======================
        // Manual Archive
        // =======================
        public IActionResult Delete(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
                return NotFound();

            customer.IsDeleted = true;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // =======================
        // Restore Archived Customer
        // =======================
        public IActionResult Restore(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
                return NotFound();

            // Restore only if debt exists
            if (customer.TotalDebt > 0)
            {
                customer.IsDeleted = false;
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Deleted));
        }
    }
}
