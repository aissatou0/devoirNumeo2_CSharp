using System;
using System.Linq;
using System.Threading.Tasks;
using BankApp.Data;
using BankApp.Models;
using BankApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    /// <summary>
    /// Implémentation de la logique métier pour les détails de compte.
    /// Le contrôleur ne fait qu'appeler ce service.
    /// </summary>
    public class AccountDetailsService : IAccountDetailsService
    {
        private readonly AppDbContext _context;
        private const int DefaultPageSize = 5;

        public AccountDetailsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AccountDetailsViewModel> BuildAsync(
            string? searchAccountNumber,
            string? typeFilter,
            int pageNumber,
            int pageSize)
        {
            if (pageSize <= 0)
                pageSize = DefaultPageSize;

            if (pageNumber <= 0)
                pageNumber = 1;

            var vm = new AccountDetailsViewModel
            {
                SearchAccountNumber = searchAccountNumber,
                CurrentTypeFilter = typeFilter,
                PageNumber = pageNumber
            };

            // 1) Aucun N° de compte saisi → juste formulaire
            if (string.IsNullOrWhiteSpace(searchAccountNumber))
            {
                vm.TotalPages = 1;
                return vm;
            }

            // 2) Récupérer le compte + ses transactions
            var account = await _context.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.AccountNumber == searchAccountNumber);

            if (account == null)
            {
                vm.AccountNotFound = true;
                vm.TotalPages = 1;
                return vm;
            }

            vm.Account = account;

            // 3) Point de départ : toutes les transactions du compte
            var query = account.Transactions.AsQueryable();

            // 4) Appliquer le filtre type (Depot / Retrait)
            if (!string.IsNullOrEmpty(typeFilter))
            {
                if (typeFilter.Equals("Depot", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.Type == TransactionType.Depot);
                }
                else if (typeFilter.Equals("Retrait", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.Type == TransactionType.Retrait);
                }
            }

            // 5) Stats (sur le jeu complet, avant pagination)
            var ordered = query.OrderByDescending(t => t.Date).ToList();

            vm.TransactionCount = ordered.Count;
            vm.TotalDeposits = ordered
                .Where(t => t.Type == TransactionType.Depot)
                .Sum(t => t.Amount);
            vm.TotalWithdrawals = ordered
                .Where(t => t.Type == TransactionType.Retrait)
                .Sum(t => t.Amount);
            vm.LastTransactionDate = ordered.FirstOrDefault()?.Date;

            // 6) Pagination
            var totalCount = ordered.Count;
            vm.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (vm.TotalPages == 0) vm.TotalPages = 1;

            if (pageNumber > vm.TotalPages)
                pageNumber = vm.TotalPages;

            vm.PageNumber = pageNumber;

            vm.Transactions = ordered
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return vm;
        }
    }
}
