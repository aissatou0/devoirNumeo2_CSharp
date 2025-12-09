using System;
using System.Collections.Generic;

namespace BankApp.Models.ViewModels
{
    public class AccountDetailsViewModel
    {
        // Champ de recherche
        public string? SearchAccountNumber { get; set; }

        // Filtre type (Depot / Retrait / null)
        public string? CurrentTypeFilter { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int TotalPages { get; set; } = 1;

        // Données principales
        public Account? Account { get; set; }
        public IEnumerable<Transaction> Transactions { get; set; } = new List<Transaction>();

        // Statistiques
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public int TransactionCount { get; set; }
        public DateTime? LastTransactionDate { get; set; }

        // Flags d'état
        public bool HasAccount => Account != null;
        public bool AccountNotFound { get; set; } = false;
    }
}
