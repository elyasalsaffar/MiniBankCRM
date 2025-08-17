using System.Collections.Generic;

namespace MiniBankCRM.Models
{
    public class Account {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = "";
        public string Currency { get; set; } = "BHD";
        public decimal Balance { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<Transaction> Transactions { get; set; } = new();
    }
}