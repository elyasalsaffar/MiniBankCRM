using System;

namespace MiniBankCRM.Models
{
    public class Transaction {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; }
        public string Type { get; set; } = "Transfer"; // Deposit/Withdrawal/Transfer

        public int AccountId { get; set; }
        public Account? Account { get; set; }
    }
}