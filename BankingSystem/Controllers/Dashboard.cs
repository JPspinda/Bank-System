using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Controllers
{
    public class Dashboard : Controller
    {
        public IActionResult AllAccounts()
        {
            return View();
        }
    }
}
