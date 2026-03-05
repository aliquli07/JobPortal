using Microsoft.AspNetCore.Mvc;
using JobPortal.Models;
using JobPortal.Repositories;

namespace JobPortal.Controllers
{
    public class AccountController : Controller
    {
        UserRepository repo;

        public AccountController(IConfiguration configuration)
        {
            repo = new UserRepository(configuration);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = repo.Login(email, password);

            if (user != null)
            {
                HttpContext.Session.SetString("user", user.Email);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.error = "Email veya password sehvdir";

            return View();
        }


        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Register(User user)
        {
            repo.Register(user);

            return RedirectToAction("Login");
        }
    }
}