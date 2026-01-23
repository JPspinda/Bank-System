using BankingSystem.Data;
using BankingSystem.Repositories.Interfaces;
using BankingSystem.Models;
using BankingSystem.Exceptions;

namespace BankingSystem.Repositories
{
    public class TransactionRepositorie : ITransactionRepositorie
    {
        private readonly ApplicationDbContext _context;
        public TransactionRepositorie(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Transaction> GetAllTransaction(int bankAccountId)
        {
            var transactions = _context.Transactions
                .Where(t => t.BankingAccountId == bankAccountId)
                .ToList();

            return transactions;
        }

        public Transaction GetTransactionById(int transactionId)
        {
            var transaction = _context.Transactions
                .FirstOrDefault(t => t.TransactionId == transactionId);

            if(transaction == null)
            {
                throw new TransactionNotFoundException($"Transaction with ID {transactionId} not found.");
            }

            return transaction;
        }
        
        public void CreateTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }
    }
}
