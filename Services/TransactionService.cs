
using System;
using UmodziBankATM.Data;
using UmodziBankATM.Models;

namespace UmodziBankATM.Services
{
    public class TransactionService
    {
        private readonly AccountRepository accountRepository;
        private readonly TransactionRepository transactionRepository;

        private const decimal MAX_WITHDRAWAL = 500000m;
        private const decimal MAX_DEPOSIT = 2000000m;
        private const decimal MAX_TRANSFER = 1000000m;

        public TransactionService(
            AccountRepository accountRepository,
            TransactionRepository transactionRepository)
        {
            this.accountRepository = accountRepository;
            this.transactionRepository = transactionRepository;
        }

        // Validates transaction amounts.
        private bool IsValidAmount(decimal amount)
        {
            return amount > 0 && amount % 1000 == 0;
        }

        // Withdraws money from an account.
        public bool Withdraw(string accountNumber, decimal amount)
        {
            BankAccount account =
                accountRepository.FindAccount(accountNumber);

            if (account == null ||
                !IsValidAmount(amount) ||
                amount > MAX_WITHDRAWAL ||
                account.Balance < amount)
                return false;

            account.Balance -= amount;

            if (!accountRepository.UpdateAccount(account))
                return false;

            RecordTransaction(accountNumber, "Withdrawal", amount,
                "Cash withdrawal");

            return true;
        }

        // Deposits money into an account.
        public bool Deposit(string accountNumber, decimal amount)
        {
            BankAccount account =
                accountRepository.FindAccount(accountNumber);

            if (account == null ||
                !IsValidAmount(amount) ||
                amount > MAX_DEPOSIT ||
                account.Balance > decimal.MaxValue - amount)
                return false;

            account.Balance += amount;

            if (!accountRepository.UpdateAccount(account))
                return false;

            RecordTransaction(accountNumber, "Deposit", amount,
                "Cash deposit");

            return true;
        }

        // Transfers money between two accounts.
        public bool Transfer(
            string senderNumber,
            string recipientNumber,
            decimal amount)
        {
            BankAccount sender =
                accountRepository.FindAccount(senderNumber);

            BankAccount recipient =
                accountRepository.FindAccount(recipientNumber);

            if (sender == null ||
                recipient == null ||
                senderNumber == recipientNumber ||
                !IsValidAmount(amount) ||
                amount > MAX_TRANSFER ||
                sender.Balance < amount ||
                recipient.Balance > decimal.MaxValue - amount)
                return false;

            decimal originalSenderBalance = sender.Balance;
            decimal originalRecipientBalance = recipient.Balance;

            string referenceId = Guid.NewGuid().ToString();

            sender.Balance -= amount;
            recipient.Balance += amount;

            if (!accountRepository.UpdateAccount(sender))
                return false;

            if (!accountRepository.UpdateAccount(recipient))
            {
                sender.Balance = originalSenderBalance;
                accountRepository.UpdateAccount(sender);
                return false;
            }

            RecordTransaction(senderNumber, "Transfer Out",
                amount, "Transfer to " + recipientNumber, referenceId);

            RecordTransaction(recipientNumber, "Transfer In",
                amount, "Transfer from " + senderNumber, referenceId);

            return true;
        }

        // Records a completed transaction.
        private void RecordTransaction(
            string accountNumber,
            string type,
            decimal amount,
            string description,
            string referenceId = null)
        {
            transactionRepository.AddTransaction(new Transaction
            {
                TransactionId = Guid.NewGuid().ToString(),
                AccountNumber = accountNumber,
                TransactionType = type,
                Amount = amount,
                TransactionDate = DateTime.Now,
                Description = description,
                ReferenceId = referenceId
            });
        }
    }
}
