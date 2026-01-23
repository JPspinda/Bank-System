using BankingSystem.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingSystem.Models
{
    public class BankingAccount
    {
        public int BankingAccountId { get; set; }
        public string UserId { get; set; }
        public int AccountNumber { get; set; } = new Random().Next(100000000, 999999999);
        public AccountType AccountType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}
