
using UmodziBankATM.Data;
using UmodziBankATM.Models;

namespace UmodziBankATM.Services
{
    public class AccountService
    {
         private readonly AccountRepository accountRepository;

        // Receives the account repository.
        public AccountService(AccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
        }

        // Retrieves an account using its account number.
        public BankAccount GetAccountDetails(string accountNumber)
        {
            return accountRepository.FindAccount(accountNumber);
        }

        // Retrieves the current balance of an account.
        public decimal? GetAccountBalance(string accountNumber)
        {
            BankAccount account =
                accountRepository.FindAccount(accountNumber);

            if (account == null)
                return null;

            return account.Balance;
        }

        // Checks whether an account is registered.
        public bool AccountExists(string accountNumber)
        {
            return accountRepository.AccountExists(accountNumber);
        }

    }
}
