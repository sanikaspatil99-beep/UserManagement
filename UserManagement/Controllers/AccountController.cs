using Microsoft.AspNetCore.Mvc;
using System;
using UserManagement.Data;
using UserManagement.Models;

namespace UserManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        //For Login    UserName=Admin123@gmail.com    and      password=123       use this only

        [HttpPost]
        public IActionResult Login(Login model)
        {
            var user = _context.AdminLogin
             .FirstOrDefault(x => x.UserName == model.UserName && x.Password == model.Password);

            if (user != null)
            {
                HttpContext.Session.SetString("User", user.UserName);
                return RedirectToAction("Dashboard", "User");
            }

            ViewBag.Error = "Invalid Credentials";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }

}
