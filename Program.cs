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
                    Console.WriteLine();
                    Console.WriteLine("Authentication successful!");

                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("========== ACCOUNT MENU ==========");
                        Console.WriteLine("1. Balance Inquiry");
                        Console.WriteLine("2. Account Details");
                        Console.WriteLine("3. Logout");
                        Console.Write("Select an option: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                decimal? balance =
                                    accountService.GetAccountBalance(accountNumber);

                                Console.WriteLine("Current Balance: MWK " +
                                    balance.Value.ToString("N2"));
                                break;

                            case "2":
                                BankAccount account =
                                    accountService.GetAccountDetails(accountNumber);

                                Console.WriteLine("Account Number: " +
                                    account.AccountNumber);
                                Console.WriteLine("Account Holder: " +
                                    account.AccountHolderName);
                                break;

                            case "3":
                                Console.WriteLine("Logging out...");
                                break;

                            default:
                                Console.WriteLine("Invalid option. Try again.");
                                break;
                        }

                        if (choice == "3")
                            break;
                    }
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
