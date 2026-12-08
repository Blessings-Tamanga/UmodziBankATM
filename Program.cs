using System;
using UmodziBankATM.Data;
using UmodziBankATM.Models;
using UmodziBankATM.Services;
using System.Linq;

namespace UmodziBankATM
{
    class Program
    {
        static void Main(string[] args)
        {
            // Initialize account storage.
            AccountRepository repository = new AccountRepository();

            // Register demo accounts.
            repository.AddAccount(new BankAccount
            {
                AccountNumber = "1002003001",
                AccountHolderName = "Tapiwa Tamanga",
                PIN = "1234",
                Balance = 850000m,
                CardNumber = "CARD001"
            });

            repository.AddAccount(new BankAccount
            {
                AccountNumber = "1002003002",
                AccountHolderName = "Tadala Phiri",
                PIN = "4321",
                Balance = 320000m,
                CardNumber = "CARD002"
            });

            // Initialize authentication service.
            AuthenticationService authentication =
                new AuthenticationService(repository);
                
            AccountService accountService = new AccountService(repository);

            Console.WriteLine("=================================");
            Console.WriteLine("       UMODZI BANK ATM");
            Console.WriteLine("=================================");

            Console.WriteLine("Registered accounts: " +
                repository.GetAllAccounts().Count());

            Console.WriteLine();

            while (true)
            {
                Console.Write("Enter account number (or EXIT): ");
                string accountNumber = Console.ReadLine();

                if (accountNumber == null ||
                    accountNumber.Trim().ToUpper() == "EXIT")
                    break;

                Console.Write("Enter PIN: ");
                string pin = Console.ReadLine();

                bool authenticated =
                    authentication.Authenticate(accountNumber, pin);

                if (authenticated)
                {
                    BankAccount account =
                        repository.FindAccount(accountNumber);

                    Console.WriteLine();
                    Console.WriteLine("Authentication successful!");
                    Console.WriteLine("Welcome, " +
                        account.AccountHolderName);
                    Console.WriteLine("Balance: MWK " +
                        account.Balance.ToString("N2"));
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Authentication failed.");

                    Console.WriteLine("Attempts remaining: " +
                        authentication.GetRemainingAttempts(accountNumber));
                }

                Console.WriteLine();
            }

            Console.WriteLine("ATM testing session ended.");
        }
    }
}
