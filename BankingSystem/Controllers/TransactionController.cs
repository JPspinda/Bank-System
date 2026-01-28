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
            try
            {
                var account = _bankAccountRepositorie.GetAccountById(bankAccountId);
                return View(account);
            }
            catch (AccountException ex)
            {
                ModelState.AddModelError("Exception", ex.Message);
                var fallback = new BankingAccount { BankingAccountId = bankAccountId };
                return RedirectToAction("BankAccount", "Dashboard", fallback);
            }
        }

        public IActionResult AllTransactions(int bankingAccountId)
        {
            var transactions = _transactionRepositorie.GetAllTransaction(bankingAccountId);
            ViewBag.BankingAccountId = bankingAccountId;
            return View(transactions);
        }

        [HttpPost]
        public IActionResult Deposit(
            int bankAccountId, 
            Transaction transaction)
        {
            transaction.BankingAccountId = bankAccountId;
            transaction.TransactionType = TransactionType.Deposit;
            transaction.TransactionDate = DateTime.Now;
            transaction.PaymentType = PaymentType.Cash;

            _bankAccountRepositorie.Deposit(transaction.BankingAccountId, transaction);
            return RedirectToAction("BankAccount", "Dashboard", new { bankAccountId = transaction.BankingAccountId });
        }

        [HttpPost]
        public IActionResult Withdraw(
            int bankAccountId, 
            Transaction transaction)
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
                return RedirectToAction("BankAccount", "Dashboard", new { bankAccountId = transaction.BankingAccountId });
            }
        }

        public IActionResult Transfer(
            int bankAccountId, 
            string email)
        {
            var user = _userManager.FindByEmailAsync(email);

            if(user.Result == null)
            {
                ModelState.AddModelError("Exception", "User not found");
                return View();
            }

            var accounts = _bankAccountRepositorie.GetAllAccountsByUser(Guid.Parse(user.Result.Id));

            ViewBag.SenderAccountId = bankAccountId;
            ViewBag.UserName = user.Result.Name + " " + user.Result.Surname;

            return View(accounts);
        }

        [HttpPost]
        public IActionResult Transfer(
            int fromBankAccountId, 
            int toBankAccountId, 
            decimal amount, 
            PaymentType paymentType)
         {
            try
            {
                var fromTransaction = new Transaction
                {
                    BankingAccountId = fromBankAccountId,
                    TransactionType = TransactionType.Transfer,
                    TransactionDate = DateTime.Now,
                    Amount = amount,
                    PaymentType = paymentType
                };
                var toTransaction = new Transaction
                {
                    BankingAccountId = toBankAccountId,
                    TransactionType = TransactionType.Transfer,
                    TransactionDate = DateTime.Now,
                    Amount = amount,
                    PaymentType = paymentType
                };
                _bankAccountRepositorie.Transfer(
                    fromBankAccountId, 
                    toBankAccountId, 
                    fromTransaction, 
                    toTransaction);
                return RedirectToAction("BankAccount", "Dashboard", new { bankAccountId = fromBankAccountId });
            }
            catch (AccountException ex)
            {
                ModelState.AddModelError("Exception", ex.Message);
                return RedirectToAction("Index", "Transaction", new { bankAccountId = fromBankAccountId });
            }
        }
    }
}
