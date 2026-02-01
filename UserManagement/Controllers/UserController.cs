using Microsoft.AspNetCore.Mvc;
using UserManagement.Interface;
using UserManagement.Models;

namespace UserManagement.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        private bool CheckLogin()
        {
            return HttpContext.Session.GetString("User") != null;
        }

        public IActionResult Dashboard()
        {
            if (!CheckLogin()) return RedirectToAction("Login", "Account");

            ViewBag.Count = _userService.GetUserCount();
            var lastFive = _userService.GetLastFiveUsers();

            return View(lastFive);
        }

        public IActionResult Index()
        {
            if (!CheckLogin()) return RedirectToAction("Login", "Account");

            var users = _userService.GetAllUsers();
            return View(users);
        }

        public IActionResult Create()
        {
            if (!CheckLogin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                user.ImagePath = "/images/" + fileName;
            }

            _userService.AddUser(user);
            TempData["Success"] = "User created successfully!";

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            _userService.DeleteUser(id);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var user = _userService.GetUserById(id);
            return View(user);
        }
        [HttpPost]
        public IActionResult Edit(User user, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                user.ImagePath = "/images/" + fileName;
            }

            _userService.UpdateUser(user);
            TempData["Success"] = "User Updated successfully!";

            return RedirectToAction("Index");
        }


        public IActionResult Details(int id)
        {
            if (!CheckLogin()) return RedirectToAction("Login", "Account");

            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();

            return View(user);
        }

    }
}
