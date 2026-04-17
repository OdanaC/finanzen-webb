using FinanZen.Web.Data;
using FinanZen.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FinanZen.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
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

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult Users()
        {
            var users = _context.Users.ToList();
            return View(users);
        }
    }
}