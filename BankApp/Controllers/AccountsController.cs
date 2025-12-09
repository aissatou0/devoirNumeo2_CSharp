using System.Threading.Tasks;
using BankApp.Models.ViewModels;
using BankApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankApp.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountDetailsService _accountDetailsService;
        private const int PageSize = 5;

        public AccountsController(IAccountDetailsService accountDetailsService)
        {
            _accountDetailsService = accountDetailsService;
        }

        // /Accounts/Details?searchAccountNumber=...&typeFilter=Depot&page=1
        public async Task<IActionResult> Details(string? searchAccountNumber, string? typeFilter, int page = 1)
        {
            AccountDetailsViewModel vm =
                await _accountDetailsService.BuildAsync(searchAccountNumber, typeFilter, page, PageSize);

            if (vm.AccountNotFound)
            {
                ModelState.AddModelError(string.Empty, "Compte introuvable.");
            }

            return View(vm);
        }
    }
}
