using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; // Password Hashing ke liye
using mywebapp.Data;
using mywebapp.Dto;
using mywebapp.Models;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

// NAYA: Session.SetString() ke liye ye using zaroori hai
using Microsoft.AspNetCore.Http;

namespace mywebapp.Controllers
{
    // AppDbContext constructor se aata hai (_context se database use hota hai)
    public class AuthController(AppDbContext _context) : Controller
    {
        // Login page dikhata hai
        public IActionResult Login()
        {
            // Register ke baad ka success message (agar ho) page ko bhej do
            ViewBag.SuccessMessage = TempData["Success Message"];
            return View();
        }

        // Register page dikhata hai
        public IActionResult Register()
        {
            return View();
        }

        // Register form submit hone par naya user database me banata hai
        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            // Check all fields are filled
            if (dto == null ||
                string.IsNullOrEmpty(dto.Username) ||
                string.IsNullOrEmpty(dto.Email) ||
                string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill All The Details";
                return View("Register");
            }

            // Check if email already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser == null)
            {
                // Naya user object banao (password abhi nahi, pehle hash hoga)
                var user = new Users
                {
                    Email = dto.Email,
                    Username = dto.Username
                };

                // PASSWORD HASHING
                // Original password ko hash karke database mein save karega
                PasswordHasher<Users> hasher = new PasswordHasher<Users>();

                user.Password = hasher.HashPassword(user, dto.Password);

                // Save user in database
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exists.";
                return View("Register");
            }

            // Register ho gaya, ab Login page par bhej do
            return RedirectToAction("Login");
        }

        // Login form submit hone par email aur password check karta hai
        [HttpPost]
        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            // Find user by email
            var isUserExist = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (isUserExist == null)
            {
                ViewBag.ErrorMessage = "User Not Found";
                return View("Login");
            }
            else
            {
                // PASSWORD VERIFICATION
                // Entered password ko database ke hashed password se verify karega
                PasswordHasher<Users> hasher = new PasswordHasher<Users>();

                var result = hasher.VerifyHashedPassword(
                    isUserExist,
                    isUserExist.Password,
                    dto.Password
                );

                if (result != PasswordVerificationResult.Failed)
                {
                    // ================= NAYA: USER KA NAAM SESSION ME SAVE KARNA =================
                    // Password sahi hone par database wale user ka Username session me rakh do.
                    // "Username" is key ka naam hai; Dashboard ka layout (_DashboardLayout.cshtml)
                    // isi key se naam utha kar navbar me dikhata hai.
                    HttpContext.Session.SetString("Username", isUserExist.Username);
                    // ============================================================================

                    TempData["Success Message"] = "Login Successful";

                    // Login theek, ab Dashboard kholo
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid Password";
                    return View("Login");
                }
            }
        }
    }
}