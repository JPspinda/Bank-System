using System.ComponentModel.DataAnnotations;

namespace BankingSystem.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [Display(Name = "Surname")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(50)]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}",
            ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [Display(Name = "Phone")]
        //[RegularExpression(@"^\s*(\+\d{1,3}\s?)?(|\d{0}|\(?\d{2}\)?[-\.\s]?)(\d{4,5}[-\.\s]?\d{4})\s*$",
        //    ErrorMessage = "Telefone em formato inválido")]
        public string PhoneNumber { get; set; }
        public string ReturnUrl { get; set; }
    }
}
