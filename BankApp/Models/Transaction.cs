using System;

namespace BankApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        // ID d'affichage (T00123…)
        public string Code { get; set; } = default!;

        public DateTime Date { get; set; }

        public TransactionType Type { get; set; }

        // Montant de la transaction
        public decimal Amount { get; set; }

        // Solde après l'opération
        public decimal BalanceAfter { get; set; }

        public string Description { get; set; } = default!;

        // FK
        public int AccountId { get; set; }
        public Account Account { get; set; } = default!;
    }
}
