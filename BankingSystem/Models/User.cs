using Microsoft.AspNetCore.Identity;

namespace BankingSystem.Models
{
    public class User : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}
