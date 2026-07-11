using GarageManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using GarageManagementSystem.Models;
using System.Linq;
using GarageManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;

namespace GarageManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenService _jwtTokenService;

        public UserController(ApplicationDbContext context, JwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password, string role)
        {
            var user = _context.Users.FirstOrDefault(x =>
                x.Email == email &&
                x.Password == password &&
                x.Role == role);

            if (user != null)
            {
                var token = _jwtTokenService.GenerateToken(user);

                //Response.Cookies.Append("JWToken", token, new CookieOptions
                //{
                //    HttpOnly = true,
                //    Expires = DateTimeOffset.Now.AddMinutes(30)
                //});
                //Response.Cookies.Append("JWToken", token, new CookieOptions
                //{
                //    HttpOnly = true,
                //    Secure = false, 
                //    SameSite = SameSiteMode.Lax,
                //    Expires = DateTimeOffset.Now.AddMinutes(30)
                //});

                Response.Cookies.Append("JWToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddSeconds(30)
                 
                });
                if (user.Role == "Admin")
                    return RedirectToAction("Index", "Dashboard");

                if (user.Role == "Mechanic")
                    return RedirectToAction("Index", "Job");

                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = "Invalid Email, Password or Role";
            return View();
        }
        // 👇 આ Method અહીં ઉમેરવો
        //public IActionResult Dashboard()
        //{
        //    if (HttpContext.Session.GetString("UserId") == null)
        //    {
        //        return RedirectToAction("Login");
        //    }

        //    if (HttpContext.Session.GetString("UserRole") != "Admin")
        //    {
        //        return RedirectToAction("Login");
        //    }

        //    ViewBag.TotalUsers = _context.Users.Count();
        //    ViewBag.TotalServices = _context.Services.Count();

        //    return View();
        //}
        //[Authorize(Roles = "Admin")]
        //public IActionResult Dashboard()
        //{
        //    ViewBag.TotalUsers = _context.Users.Count();
        //    ViewBag.TotalServices = _context.Services.Count();

        //    return View();
        //}
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var checkUser = _context.Users.FirstOrDefault(x => x.Email == user.Email);

            if (checkUser != null)
            {
                ViewBag.Error = "Email already exists.";
                return View(user);
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Registration Successful.";

            return RedirectToAction("Login");
        }

        //public IActionResult Logout()
        //{
        //    HttpContext.Session.Clear();
        //    return RedirectToAction("Login");
        //}
        public IActionResult Logout()
        {
            Response.Cookies.Delete("JWToken");
            return RedirectToAction("Login");
        }
        // USER LIST
        // ================= USER LIST =================
        public IActionResult Index(string search)
        {
            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(x =>
                    x.FullName.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.Role.Contains(search));
            }

            return View(users.ToList());
        }

        // ================= CREATE =================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            if (_context.Users.Any(x => x.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View(user);
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "User added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DETAILS =================

        public IActionResult Details(int id)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserId == id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // ================= EDIT =================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserId == id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            _context.Users.Update(user);
            _context.SaveChanges();

            TempData["Success"] = "User updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE (SweetAlert AJAX) =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserId == id);

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User not found."
                });
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                message = "User deleted successfully."
            });
        }

    }
}