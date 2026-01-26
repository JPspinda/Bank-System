using BankingSystem.Models;

namespace BankingSystem.Repositories.Interfaces
{
    public interface IBankAccountRepositorie
    {
        List<BankingAccount> GetAllAccountsByUser(Guid userId);

        void CreateBankAccount(BankingAccount bankingAccount);

        BankingAccount GetAccountById(int account);

        void DisableAccount(int accountId);

        void Deposit(int bankAccountId, Transaction transaction);

        void Withdraw(int bankAccountId, Transaction transaction);

        void Transfer(int fromBankAccountId, int toBankAccountId, Transaction fromTransaction, Transaction toTransaction);
    }
}
