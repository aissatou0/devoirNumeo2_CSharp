using System;
using System.Collections.Generic;

namespace BankApp.Models
{
    public class Account
    {
        public int Id { get; set; }

        // N° Compte (ex: C00123456)
        public string AccountNumber { get; set; } = default!;

        public string HolderName { get; set; } = default!; // Titulaire

        public AccountType Type { get; set; }

        public decimal CurrentBalance { get; set; }

        public DateTime CreatedAt { get; set; }

        public AccountStatus Status { get; set; }

        public DateTime? UnblockDate { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
