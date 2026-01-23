namespace BankingSystem.Exceptions
{
    public class AccountException : Exception
    {
        public AccountException() : base("Account not found") { }

        public AccountException(string message) : base(message) { }

        public AccountException(string message, Exception inner) : base(message, inner) { }
    }
}
