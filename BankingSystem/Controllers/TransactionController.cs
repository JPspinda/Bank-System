using BankingSystem.Enums;
using BankingSystem.Models;
using BankingSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ITransactionRepositorie _transactionRepositorie;
        private readonly IBankAccountRepositorie _bankAccountRepositorie;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public TransactionController(
            ITransactionRepositorie transactionRepositorie,
            IBankAccountRepositorie bankAccountRepositorie,
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _transactionRepositorie = transactionRepositorie;
            _bankAccountRepositorie = bankAccountRepositorie;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Deposit(int bankAccountId)
        {
            ViewBag.BankAccountId = bankAccountId;

            return View();
        }

        [HttpPost]
        public IActionResult Deposit(int bankAccountId, Transaction transaction)
        {
            transaction.BankingAccountId = bankAccountId;
            transaction.TransactionType = TransactionType.Deposit;
            transaction.TransactionDate = DateTime.Now;

            _bankAccountRepositorie.Deposit(transaction.BankingAccountId, transaction);
            return RedirectToAction("BankAccount", "Dashboard", new { bankAccountId = transaction.BankingAccountId });
        }
    }
}
