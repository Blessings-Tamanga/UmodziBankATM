
namespace UmodziBankATM.Models
{
    public class BankAccount
    {
        public string AccountNumber { get; set; }

        public string AccountHolderName { get; set; }

        public string PIN { get; set; }

        public decimal Balance { get; set; }

        public string CardNumber { get; set; }
    }
}
