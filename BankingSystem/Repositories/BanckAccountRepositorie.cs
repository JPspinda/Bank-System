using BankingSystem.Data;
using BankingSystem.Models;
using BankingSystem.Repositories.Interfaces;

namespace BankingSystem.Repositories
{
    public class BanckAccountRepositorie : IBanckAccountRepositorie
    {
        private readonly ApplicationDbContext _context;

        public BanckAccountRepositorie(ApplicationDbContext context)
        {
            _context = context;
        }

        public void CreateBankAccount(BankingAccount bankingAccount)
        {
            _context.BankingAccounts.Add(bankingAccount);
        }

        public List<BankingAccount> GetAllAccountsByUser(Guid userId)
        {
            var accounts = _context.BankingAccounts
                .Where(account => account.UserId == userId.ToString())
                .ToList();

            return accounts;
        }
    }
}
