
using System.Collections.Generic;
using UmodziBankATM48.Models;

namespace UmodziBankATM48.Data
{
    public class AccountRepository
    {
        // Stores accounts using account numbers as dictionary keys.
        private readonly Dictionary<string, BankAccount> accounts;

        // Initializes the account dictionary.
        public AccountRepository()
        {
            accounts = new Dictionary<string, BankAccount>();
        }

        // Adds a new account if its account number is not registered.
        public bool AddAccount(BankAccount account)
        {
            if (account == null || accounts.ContainsKey(account.AccountNumber))
                return false;

            accounts.Add(account.AccountNumber, account);
            return true;
        }

        // Finds an account using its account number.
        public BankAccount FindAccount(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return null;

            accounts.TryGetValue(accountNumber, out BankAccount account);
            return account;
        }

        // Checks whether an account number is registered.
        public bool AccountExists(string accountNumber)
        {
            return !string.IsNullOrWhiteSpace(accountNumber)
                   && accounts.ContainsKey(accountNumber);
        }

        // Retrieves all registered accounts.
        public IEnumerable<BankAccount> GetAllAccounts()
        {
            return accounts.Values;
        }

        // Replaces an existing account record.
        public bool UpdateAccount(BankAccount account)
        {
            if (account == null || !accounts.ContainsKey(account.AccountNumber))
                return false;

            accounts[account.AccountNumber] = account;
            return true;
        }

        // Removes an account using its account number.
        public bool RemoveAccount(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return false;

            return accounts.Remove(accountNumber);
        }
    }
}
