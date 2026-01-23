using BankingSystem.Exceptions;
using BankingSystem.Models;
using BankingSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Controllers
{
    public class Dashboard : Controller
    {
        private readonly IBankAccountRepositorie _bankAccountRepositorie;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public Dashboard(
            IBankAccountRepositorie bankAccountRepositorie,
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _bankAccountRepositorie = bankAccountRepositorie;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult AllAccounts()
        {
            var userId = _userManager.GetUserId(User);

            var accounts = _bankAccountRepositorie.GetAllAccountsByUser(Guid.Parse(userId));

            return View(accounts);
        }

        [HttpPost]
        public IActionResult CreateAccount(BankingAccount bankingAccount)
        {
            var userId = _userManager.GetUserId(User);
            bankingAccount.UserId = userId;
            _bankAccountRepositorie.CreateBankAccount(bankingAccount);
            return RedirectToAction(nameof(AllAccounts));
        }

        public IActionResult BankAccount(int bankAccountId)
        {
            try
            {
                var account = _bankAccountRepositorie.GetAccountById(bankAccountId);
                return View(account);
            }
            catch (AccountException ex)
            {
                ModelState.AddModelError("Exception", ex.Message);
                return View(); 
            }
        }

        [HttpPost]
        public IActionResult DisableAccount(int bankAccountId)
        {
            _bankAccountRepositorie.DisableAccount(bankAccountId);
            return RedirectToAction(nameof(AllAccounts));
        }
    }
}
