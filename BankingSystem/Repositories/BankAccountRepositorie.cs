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
            if(bankingAccount.AccountType is AccountType.Checking)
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

            if(bankingAccount is null)
            {
                throw new AccountException($"ID account {account} does not exist in the system.");
            }
            if(bankingAccount.IsActive is false)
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

            if(account is null)
            {
                throw new AccountException($"ID account {bankAccountId} does not exist in the system.");
            }
            if(account.IsActive is false)
            {
                throw new AccountException($"ID account {bankAccountId} is disabled.");
            }
            account.Balance += transaction.Amount;
            
            account.Transactions.Add(transaction);
            _transactionRepositorie.CreateTransaction(transaction);
            _context.SaveChanges();
        }

        public void Withdraw(int bankAccountId, Transaction transaction)
        {
            var account = GetAccountById(bankAccountId);

            if (account is null)
            {
                throw new AccountException($"ID account {bankAccountId} does not exist in the system.");
            }
            if (account.IsActive is false)
            {
                throw new AccountException($"ID account {bankAccountId} is disabled.");
            }
            if(account.Balance + account.CreditLimit < transaction.Amount)
            {
                throw new AccountException($"Insufficient funds for withdrawal from account ID {bankAccountId}.");
            }

            if (account.AccountType is AccountType.Savings)
            {
                if(account.Balance < transaction.Amount)
                {
                    throw new AccountException($"Insufficient funds in balance for withdrawal from account ID {bankAccountId}.");
                }

                transaction.PaymentType = PaymentType.DebitCard;
                account.Balance -= transaction.Amount;
                account.Transactions.Add(transaction);
                _transactionRepositorie.CreateTransaction(transaction);
                _context.SaveChanges();
            }
            
            if(account.AccountType is AccountType.Checking)
            {
                if (transaction.PaymentType is PaymentType.DebitCard || transaction.PaymentType is PaymentType.Cash)
                {
                    if(account.Balance < transaction.Amount)
                    {
                        throw new AccountException($"Insufficient funds in balance for withdrawal from account ID {bankAccountId} using Debit Card.");
                    }

                    account.Balance -= transaction.Amount;
                    account.Transactions.Add(transaction);
                    _transactionRepositorie.CreateTransaction(transaction);
                    _context.SaveChanges();
                }
                else if (transaction.PaymentType is PaymentType.CreditCard)
                {
                    if(account.CreditLimit < transaction.Amount)
                    {
                        throw new AccountException($"Insufficient credit limit for withdrawal from account ID {bankAccountId} using Credit Card.");
                    }

                    account.CreditLimit -= transaction.Amount;
                    account.Transactions.Add(transaction);
                    _transactionRepositorie.CreateTransaction(transaction);
                    _context.SaveChanges();
                }
            }  
        }

        public void Transfer(int fromBankAccountId, int toBankAccountId, Transaction fromTransaction, Transaction toTransaction)
        {
            var fromAccount = GetAccountById(fromBankAccountId);
            var toAccount = GetAccountById(toBankAccountId);
            if(fromAccount is null)
            {
                throw new AccountException($"ID account {fromBankAccountId} does not exist in the system.");
            }
            if(toAccount is null)
            {
                throw new AccountException($"ID account {toBankAccountId} does not exist in the system.");
            }
            if(fromAccount.IsActive is false)
            {
                throw new AccountException($"ID account {fromBankAccountId} is disabled.");
            }
            if(toAccount.IsActive is false)
            {
                throw new AccountException($"ID account {toBankAccountId} is disabled.");
            }
            if(fromAccount.BankingAccountId == toAccount.BankingAccountId)
            {
                throw new AccountException("Cannot transfer to the same account.");
            }
            if (fromAccount.Balance + fromAccount.CreditLimit < fromTransaction.Amount)
            {
                throw new AccountException($"Insufficient funds for transfer from account ID {fromBankAccountId}.");
            }

            if(fromTransaction.PaymentType is PaymentType.DebitCard || fromTransaction.PaymentType is PaymentType.Cash)
            {
                if(fromAccount.Balance < fromTransaction.Amount)
                {
                    throw new AccountException($"Insufficient funds in balance for transfer from account ID {fromBankAccountId} using Debit Card.");
                }
                fromAccount.Balance -= fromTransaction.Amount;
                toAccount.Balance += toTransaction.Amount;
            }
            else if(fromTransaction.PaymentType is PaymentType.CreditCard)
            {
                if(fromAccount.CreditLimit < fromTransaction.Amount)
                {
                    throw new AccountException($"Insufficient credit limit for transfer from account ID {fromBankAccountId} using Credit Card.");
                }
                if(fromAccount.AccountType is not AccountType.Checking)
                {
                    throw new AccountException($"Only Checking accounts can use Credit Card for transfers. Account ID {fromBankAccountId} is not Checking.");
                }
                fromAccount.CreditLimit -= fromTransaction.Amount;
                toAccount.Balance += toTransaction.Amount;
            }

            fromAccount.Transactions.Add(fromTransaction);
            toAccount.Transactions.Add(toTransaction);
            _transactionRepositorie.CreateTransaction(fromTransaction);
            _transactionRepositorie.CreateTransaction(toTransaction);
            _context.SaveChanges();
        }
    }
}
