using System;

namespace PersonalFinanceTracker.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime TxnDate { get; set; }
        public int AccountId { get; set; }
        public int CategoryId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TransactionView
    {
        public int Id { get; set; }
        public DateTime TxnDate { get; set; }
        public string AccountName { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
    }
}
