using BankingSystem.Models;

namespace BankingSystem.Repositories.Interfaces
{
    public interface ITransactionRepositorie
    {
        List<Transaction> GetAllTransaction(int bankAccountId);
        Transaction GetTransactionById(int transactionId);
        void CreateTransaction(Transaction transaction);
    }
}
