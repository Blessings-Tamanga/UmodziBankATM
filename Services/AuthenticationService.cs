
using System.Collections.Generic;
using UmodziBankATM.Data;
using UmodziBankATM.Models;

namespace UmodziBankATM.Services
{
    public class AuthenticationService
    {
        
        private readonly AccountRepository accountRepository;

        // Tracks failed PIN attempts for each account.
        private readonly Dictionary<string, int> failedAttempts;

        private const int MAX_ATTEMPTS = 3;

        // Receives the account repository through dependency injection.
        public AuthenticationService(AccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
            failedAttempts = new Dictionary<string, int>();
        }

        // Checks whether an account has reached its attempt limit.
        public bool IsAccountLocked(string accountNumber)
        {
            return failedAttempts.ContainsKey(accountNumber)
                   && failedAttempts[accountNumber] >= MAX_ATTEMPTS;
        }

        // Authenticates an account using its account number and PIN.
        public bool Authenticate(string accountNumber, string pin)
        {
            if (string.IsNullOrWhiteSpace(accountNumber) ||
                string.IsNullOrWhiteSpace(pin))
            {
                return false;
            }

            if (IsAccountLocked(accountNumber))
                return false;

            BankAccount account = accountRepository.FindAccount(accountNumber);

            if (account == null || account.PIN != pin)
            {
                if (!failedAttempts.ContainsKey(accountNumber))
                    failedAttempts[accountNumber] = 0;

                failedAttempts[accountNumber]++;
                return false;
            }

            // Clear failed attempts after successful authentication.
            failedAttempts.Remove(accountNumber);

            return true;
        }

        // Returns the remaining authentication attempts.
        public int GetRemainingAttempts(string accountNumber)
        {
            if (IsAccountLocked(accountNumber))
                return 0;

            if (!failedAttempts.ContainsKey(accountNumber))
                return MAX_ATTEMPTS;

            return MAX_ATTEMPTS - failedAttempts[accountNumber];
        }
    }
}
