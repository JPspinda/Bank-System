using BankingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BankingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public HomeController(
            ILogger<HomeController> logger,
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
        {
            if (User.Identity.IsAuthenticated)
            {
                // Redireciona para a página do Dashboard, por exemplo
                return RedirectToAction("AllAccounts", "Dashboard");
            }

            return View();
        }
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
