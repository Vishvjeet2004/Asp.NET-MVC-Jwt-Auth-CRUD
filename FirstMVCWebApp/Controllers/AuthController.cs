using FirstMVCWebApp.Data;
using FirstMVCWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FirstMVCWebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            if (!ModelState.IsValid)
                return View("Register", dto);

            var exists = await _context.Users.AnyAsync(x => x.Email == dto.Email);
            if (exists)
            {
                ViewBag.ErrorMessage = "User already exists";
                return View("Register", dto);
            }

            var user = new User
            {
                Name = dto.Name,
                UserName = dto.UserName,
                Email = dto.Email,
                Password = dto.Password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registered successfully";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null || user.Password != dto.Password)
            {
                ViewBag.ErrorMessage = "Invalid credentials";
                return View("Login", dto);
            }

            var token = GenerateToken(user);

            Response.Cookies.Append("jwt_key", token, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddHours(1)
            });

            return RedirectToAction("Index", "Dashboard");
        }

        private string GenerateToken(User user)
        {
            var key = Encoding.UTF8.GetBytes("e02745549f4b1e355947c7811a927447a17e8c7b35fbe1bbfabb7135c02f2bcf");

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Email)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt_key");
            return RedirectToAction("Login");
        }
    }
}