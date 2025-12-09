using System.Threading.Tasks;
using BankApp.Models.ViewModels;

namespace BankApp.Services
{
    /// <summary>
    /// Service de haut niveau chargé de construire le modèle
    /// de détails de compte (recherche, filtre, pagination, stats).
    /// </summary>
    public interface IAccountDetailsService
    {
        Task<AccountDetailsViewModel> BuildAsync(
            string? searchAccountNumber,
            string? typeFilter,
            int pageNumber,
            int pageSize);
    }
}
