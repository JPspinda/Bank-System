using BankingSystem.Models;

namespace BankingSystem.Repositories.Interfaces
{
    public interface IBankAccountRepositorie
    {
        List<BankingAccount> GetAllAccountsByUser(Guid userId);

        void CreateBankAccount(BankingAccount bankingAccount);

        BankingAccount GetAccountById(int account);

        void Deposit(int accountId, decimal amount);
    }
}
