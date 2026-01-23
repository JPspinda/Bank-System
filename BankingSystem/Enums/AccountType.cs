using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Enums
{
    public enum AccountType
    {
        [Display(Name = "Checking Account")]
        Checking,
        [Display(Name = "Saving Account")]
        Savings,
        [Display(Name = "Fixed Deposit")]
        FixedDeposit,
        [Display(Name = "Business Account")]
        Business
    }
}
