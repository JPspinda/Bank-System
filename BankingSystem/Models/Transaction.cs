using System.ComponentModel.DataAnnotations.Schema;
using BankingSystem.Enums;

namespace BankingSystem.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int BankingAccountId { get; set; }
        public DateTime TransactionDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public TransactionType TransactionType { get; set; }
        public PaymentType PaymentType { get; set; }
    }
}
