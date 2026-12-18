using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill All The Details";
                return View("Register");

            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser == null)
            {
                var user = new Users
                {
                    Email = dto.Email,
                    Password = dto.Password,
                    Username = dto.Username
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exists.";
                return View("Register");
            }
            return RedirectToAction("login");
        }

        [HttpPost]
        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            var isUserExist = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (isUserExist == null)
            {
                ViewBag.ErrorMessage = "User Not Found";
                return View("Login");
            }
            else
            {
                if (isUserExist.Password == dto.Password)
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

};

