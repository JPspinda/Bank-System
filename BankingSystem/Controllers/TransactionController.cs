using BankingSystem.Enums;
using BankingSystem.Exceptions;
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

        public IActionResult Index(int bankAccountId)
        {
            var transactions = _bankAccountRepositorie.GetAccountById(bankAccountId);
            return View(transactions);
        }

        public IActionResult AllTransactions(int bankingAccountId)
        {
            var transactions = _transactionRepositorie.GetAllTransaction(bankingAccountId);
            ViewBag.BankingAccountId = bankingAccountId;
            return View(transactions);
        }

        [HttpPost]
        public IActionResult Deposit(int bankAccountId, Transaction transaction)
        {
            transaction.BankingAccountId = bankAccountId;
            transaction.TransactionType = TransactionType.Deposit;
            transaction.TransactionDate = DateTime.Now;
            transaction.PaymentType = PaymentType.Cash;

            _bankAccountRepositorie.Deposit(transaction.BankingAccountId, transaction);
            return RedirectToAction("BankAccount", "Dashboard", new { bankAccountId = transaction.BankingAccountId });
        }

        [HttpPost]
        public IActionResult Withdraw(int bankAccountId, Transaction transaction)
        {
            try
            {
                transaction.BankingAccountId = bankAccountId;
                transaction.TransactionType = TransactionType.Withdraw;
                transaction.TransactionDate = DateTime.Now;

                _bankAccountRepositorie.Withdraw(transaction.BankingAccountId, transaction);
                return RedirectToAction("BankAccount", "Dashboard", new { bankAccountId = transaction.BankingAccountId });
            }
            catch (AccountException ex)
            {
                ModelState.AddModelError("Exception", ex.Message);
                return RedirectToAction("Index", "Transaction", new { bankAccountId = transaction.BankingAccountId });
            }
        }
    }
}
