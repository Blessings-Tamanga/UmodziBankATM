using System.Collections.Generic;
using System.Linq;
using UmodziBankATM.Models;

namespace UmodziBankATM.Data
{
    public class TransactionRepository
    {
        private readonly List<Transaction> transactions;

        public TransactionRepository()
        {
            transactions = new List<Transaction>();
        }

        // Stores a transaction.
        public void AddTransaction(Transaction transaction)
        {
            if (transaction != null)
                transactions.Add(transaction);
        }

        // Retrieves all transactions for an account.
        public IEnumerable<Transaction> GetAccountTransactions(
            string accountNumber)
        {
            return transactions.Where(t =>
                t.AccountNumber == accountNumber);
        }

        // Retrieves the latest transactions for an account.
        public IEnumerable<Transaction> GetLatestTransactions(
            string accountNumber, int count)
        {
            return GetAccountTransactions(accountNumber)
                .OrderByDescending(t => t.TransactionDate)
                .Take(count);
        }
    }
}