
using UmodziBankATM.Data;
using UmodziBankATM.Models;

namespace UmodziBankATM.Services
{
    public class PINChangeService
    {
        private readonly AccountRepository accountRepository;
        private readonly TransactionRepository transactionRepository;

        public PINChangeService(
            AccountRepository accountRepository,
            TransactionRepository transactionRepository)
        {
            this.accountRepository = accountRepository;
            this.transactionRepository = transactionRepository;
        }

        // Changes an account's PIN after validating the old PIN.
        public bool ChangePIN(
            string accountNumber,
            string oldPIN,
            string newPIN,
            string confirmPIN)
        {
            BankAccount account =
                accountRepository.FindAccount(accountNumber);

            if (account == null || account.PIN != oldPIN)
                return false;

            if (newPIN == null ||
                newPIN.Length != 4 ||
                !IsFourDigitPIN(newPIN))
                return false;

            if (newPIN == oldPIN || newPIN != confirmPIN)
                return false;

            string previousPIN = account.PIN;
            account.PIN = newPIN;

            if (!accountRepository.UpdateAccount(account))
            {
                account.PIN = previousPIN;
                return false;
            }

            transactionRepository.AddTransaction(new Transaction
            {
                TransactionId = System.Guid.NewGuid().ToString(),
                AccountNumber = accountNumber,
                TransactionType = "PIN Change",
                Amount = 0m,
                TransactionDate = System.DateTime.Now,
                Description = "Account PIN changed"
            });

            return true;
        }

        // Ensures the PIN contains exactly four digits.
        private bool IsFourDigitPIN(string pin)
        {
            foreach (char digit in pin)
            {
                if (!char.IsDigit(digit))
                    return false;
            }

            return true;
        }
    }
}
