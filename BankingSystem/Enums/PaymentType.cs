using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Enums
{
    public enum PaymentType
    {
        [Display(Name = "Credit")]
        CreditCard,
        [Display(Name = "Debit")]
        DebitCard,
        [Display(Name = "Cash")]
        Cash
    }
}
