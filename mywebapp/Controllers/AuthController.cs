
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; // Password Hashing ke liye
using mywebapp.Data;
using mywebapp.Dto;
using mywebapp.Models;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace mywebapp.Controllers
{
    public class AuthController(AppDbContext _context) : Controller
    {
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["Success Message"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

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

            return RedirectToAction("Login");
        }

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
                    TempData["Success Message"] = "Login Successful";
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
