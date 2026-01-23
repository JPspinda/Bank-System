using BankingSystem.Data;
using BankingSystem.Exceptions;
using BankingSystem.Models;
using BankingSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using BankingSystem.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Repositories
{
    public class BankAccountRepositorie : IBankAccountRepositorie
    {
        private readonly ApplicationDbContext _context;
        private readonly ITransactionRepositorie _transactionRepositorie;

        public BankAccountRepositorie(
            ApplicationDbContext context,
            ITransactionRepositorie transactionRepositorie)
        {
            _context = context;
            _transactionRepositorie = transactionRepositorie;
        }

        public void CreateBankAccount(BankingAccount bankingAccount)
        {
            if(bankingAccount.AccountType == AccountType.Checking)
            {
                bankingAccount.CreditLimit = 1000;
            }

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
                                .Include(acc => acc.Transactions)
                                .FirstOrDefault(acc => acc.BankingAccountId == account);

            if(bankingAccount == null)
            {
                throw new AccountException($"ID account {account} does not exist in the system.");
            }
            if(bankingAccount.IsActive == false)
            {
                throw new AccountException($"ID account {account} is disabled.");
            }

            return bankingAccount;
        }

        public void DisableAccount(int accountId)
        {
            var bankingAccount = GetAccountById(accountId);
            bankingAccount.IsActive = false;
            _context.SaveChanges();
        }

        public void Deposit(int bankAccountId, Transaction transaction)
        {
            var account = GetAccountById(bankAccountId);

            if(account == null)
            {
                throw new AccountException($"ID account {bankAccountId} does not exist in the system.");
            }
            if(account.IsActive == false)
            {
                throw new AccountException($"ID account {bankAccountId} is disabled.");
            }
            account.Balance += transaction.Amount;
            
            account.Transactions.Add(transaction);
            _transactionRepositorie.CreateTransaction(transaction);
            _context.SaveChanges();
        }
    }
}
