using System;

namespace UmodziBankATM.Models
{
    public class Transaction
    {
        public string TransactionId { get; set; }

        public string AccountNumber { get; set; }

        public string TransactionType { get; set; }

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public string Description { get; set; }

        public string ReferenceId { get; set; }
    }
}