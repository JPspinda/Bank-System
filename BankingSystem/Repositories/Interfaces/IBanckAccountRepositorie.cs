using BankingSystem.Models;

namespace BankingSystem.Repositories.Interfaces
{
    public interface IBanckAccountRepositorie
    {
        List<BankingAccount> GetAllAccountsByUser(Guid userId);

        void CreateBankAccount(BankingAccount bankingAccount);
    }
}
