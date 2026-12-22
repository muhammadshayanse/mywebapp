// =====================================================
// FILE: Controllers/DashboardController.cs
// Dashboard ke tamam pages isi ek controller se khulte hain.
// Har page ka apna section hai.
// =====================================================

// MVC Controller aur IActionResult ke liye
using Microsoft.AspNetCore.Mvc;

// Database se data retrieve karne ke liye
using Microsoft.EntityFrameworkCore;

// AppDbContext database connection ke liye
using mywebapp.Data;
using mywebapp.Models;


namespace mywebapp.Controllers
{
    public class DashboardController : Controller
    {
        // =====================================================
        // DATABASE CONNECTION
        // Tamam sections isi context se database use karte hain.
        // =====================================================

        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // 1. OVERVIEW SECTION
        // URL: /Dashboard/Index     View: Index.cshtml
        // =====================================================

        public async Task<IActionResult> Index()
        {
            // Products: database se asal ginti
            ViewBag.ProductCount = await _context.Products.CountAsync();

            //// Orders: database se asal ginti
            //ViewBag.OrderCount = await _context.Orders.CountAsync();

            //// Customers: database se asal ginti
            //ViewBag.CustomerCount = await _context.Customers.CountAsync();

            //// Revenue: tamam orders ki raqam ka total
            //ViewBag.Revenue = await _context.Orders.SumAsync(o => o.TotalAmount);

            return View();
        }


        // =====================================================
        // 2. PRODUCTS SECTION
        // URL: /Dashboard/Products  View: Products.cshtml
        // =====================================================

        // Database se tamam products dikhane ke liye
        public async Task<IActionResult> Products()
        {
            var list = await _context.Products.ToListAsync();

            return View(list);
        }

        // Naya product save ya purana update karne ke liye
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProduct(Product input)
        {
            if (string.IsNullOrWhiteSpace(input.ProductName))
            {
                TempData["Error"] = "Product name is required.";
                return RedirectToAction(nameof(Products));
            }

            // Description khali ho to null ke bajaye khali text
            input.ProductDescription ??= "";

            if (input.ProductId == 0)
            {
                // Naya product (ID database khud dega)
                _context.Products.Add(input);
            }
            else
            {
                // Purana product dhoondo aur us ki values badlo
                var product = await _context.Products.FindAsync(input.ProductId);

                if (product == null)
                {
                    TempData["Error"] = "Product not found.";
                    return RedirectToAction(nameof(Products));
                }

                product.ProductName = input.ProductName;
                product.ProductDescription = input.ProductDescription;
                product.ProductPrice = input.ProductPrice;
                product.ProductVariation = input.ProductVariation;
            }

            // Yahin data database mein save hota hai
            await _context.SaveChangesAsync();

            TempData["Message"] = "Product saved successfully.";
            return RedirectToAction(nameof(Products));
        }

        // Product delete karne ke liye
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction(nameof(Products));
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Product deleted successfully.";
            return RedirectToAction(nameof(Products));
        }


        // =====================================================
        // 3. CATEGORIES SECTION
        // URL: /Dashboard/Categories  View: Categories.cshtml
        // =====================================================

        public IActionResult Categories()
        {
            return View();
        }


        // =====================================================
        // 4. ORDERS SECTION
        // URL: /Dashboard/Orders      View: Orders.cshtml
        // =====================================================

        public IActionResult Orders()
        {
            return View();
        }


        // =====================================================
        // 5. CUSTOMERS SECTION
        // URL: /Dashboard/Customers   View: Customers.cshtml
        // =====================================================

        public IActionResult Customers()
        {
            return View();
        }


        // =====================================================
        // 6. REVENUE SECTION
        // URL: /Dashboard/Revenue     View: Revenue.cshtml
        // =====================================================

        public IActionResult Revenue()
        {
            return View();
        }


        // =====================================================
        // 7. USERS SECTION
        // URL: /Dashboard/Users       View: Users.cshtml
        // =====================================================

        // Registered users ki list dikhane ke liye
        public async Task<IActionResult> Users()
        {
            // Database se tamam users retrieve karo
            var users = await _context.Users.ToListAsync();

            // Users ka data Users.cshtml ko bhejo
            return View(users);
        }

        // User ko database se delete karne ke liye
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // ID ke through selected user find karo
            var user = await _context.Users.FindAsync(id);

            // User nahi mila to error message show karo
            if (user == null)
            {
                TempData["Error"] = "User not found.";

                return RedirectToAction(nameof(Users));
            }

            // Selected user ko delete karo
            _context.Users.Remove(user);

            // Database mein changes save karo
            await _context.SaveChangesAsync();

            // Successful deletion message
            TempData["Message"] = "User deleted successfully.";

            // Users page par wapas jao
            return RedirectToAction(nameof(Users));
        }
    }
}