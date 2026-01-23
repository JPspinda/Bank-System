using BankingSystem.Data;
using BankingSystem.Exceptions;
using BankingSystem.Models;
using BankingSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BankingSystem.Repositories
{
    public class BankAccountRepositorie : IBankAccountRepositorie
    {
        private readonly ApplicationDbContext _context;

        public BankAccountRepositorie(ApplicationDbContext context)
        {
            _context = context;
        }

        public void CreateBankAccount(BankingAccount bankingAccount)
        {
            _context.BankingAccounts.Add(bankingAccount);
            _context.SaveChanges();
        }

        public List<BankingAccount> GetAllAccountsByUser(Guid userId)
        {
            var accounts = _context.BankingAccounts
                .Where(account => account.UserId == userId.ToString())
                .ToList();

            return accounts;
        }

        public BankingAccount GetAccountById(int account)
        {
            var bankingAccount = _context.BankingAccounts
                                .FirstOrDefault(acc => acc.BankingAccountId == account);

            if (bankingAccount == null)
            {
                // Agora o erro é específico!
                throw new AccountNotFoundException($"ID account {account} does not exist in the system.");
            }

            return bankingAccount;
        }

        public void Deposit(int accountId, decimal amount)
        {
            var bankingAccount = GetAccountById(accountId);
            bankingAccount.Balance += amount;
            _context.SaveChanges();
        }
    }
}
