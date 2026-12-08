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

            // Initialize transaction storage.
            TransactionRepository transactionRepository =
                new TransactionRepository();

            // Initialize transaction service.
            TransactionService transactionService =
                new TransactionService(repository, transactionRepository);

            // Initialize PIN change service.
            PINChangeService pinChangeService =
                new PINChangeService(repository, transactionRepository);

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
                        Console.WriteLine("3. Mini Statement");
                        Console.WriteLine("4. Cash Withdrawal");
                        Console.WriteLine("5. Cash Deposit");
                        Console.WriteLine("6. Fund Transfer");
                        Console.WriteLine("7. Change PIN");
                        Console.WriteLine("8. Logout");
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
                                var history = transactionRepository
                                    .GetLatestTransactions(accountNumber, 5);

                                Console.WriteLine("\n===== MINI STATEMENT =====");

                                foreach (var transaction in history)
                                {
                                    Console.WriteLine(
                                        transaction.TransactionDate.ToString("g") +
                                        " | " + transaction.TransactionType +
                                        " | MWK " + transaction.Amount.ToString("N2"));
                                }

                                break;

                            case "4":
                                Console.Write("Enter withdrawal amount: MWK ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal withdrawal))
                                {
                                    bool withdrawn =
                                        transactionService.Withdraw(accountNumber, withdrawal);

                                    Console.WriteLine(withdrawn
                                        ? "Withdrawal successful."
                                        : "Withdrawal failed. Check amount and balance.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount.");
                                }
                                break;

                            case "5":
                                Console.Write("Enter deposit amount: MWK ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal deposit))
                                {
                                    bool deposited =
                                        transactionService.Deposit(accountNumber, deposit);

                                    Console.WriteLine(deposited
                                        ? "Deposit successful."
                                        : "Deposit failed. Check the amount.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount.");
                                }
                                break;

                            case "6":
                                Console.Write("Enter recipient account number: ");
                                string recipient = Console.ReadLine();

                                Console.Write("Enter transfer amount: MWK ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal transfer))
                                {
                                    bool transferred =
                                        transactionService.Transfer(
                                            accountNumber, recipient, transfer);

                                    Console.WriteLine(transferred
                                        ? "Transfer successful."
                                        : "Transfer failed. Check recipient, amount and balance.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount.");
                                }
                                break;

                            case "7":
                                {
                                    Console.Write("Enter current PIN: ");
                                    string oldPIN = Console.ReadLine();

                                    Console.Write("Enter new PIN: ");
                                    string newPIN = Console.ReadLine();

                                    Console.Write("Confirm new PIN: ");
                                    string confirmPIN = Console.ReadLine();

                                    bool changed = pinChangeService.ChangePIN(
                                        accountNumber,
                                        oldPIN,
                                        newPIN,
                                        confirmPIN);

                                    Console.WriteLine(changed
                                        ? "PIN changed successfully."
                                        : "PIN change failed. Check your details.");

                                    break;
                                }

                            default:
                                Console.WriteLine("Invalid option. Try again.");
                                break;
                        }

                        if (choice == "7")
                        {
                            break;
                        }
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
