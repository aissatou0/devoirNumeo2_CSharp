using System;
using System.Linq;
using BankApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BankApp.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.EnsureCreated();


            if (context.Accounts.Any())
                return; // déjà rempli

            
            var rnd = new Random();

string[] prenoms = { "Amadou", "Aïcha", "Moussa", "Fatou", "Ibrahima", "Ousmane", "Khadija", "Mariam", "Abdoulaye", "Seynabou" };
string[] noms = { "Diallo", "Ndiaye", "Ba", "Diop", "Sow", "Fall", "Kane", "Sy", "Gueye", "Touré" };

var accounts = new List<Account>();

for (int i = 1; i <= 5; i++)
{
    var prenom = prenoms[rnd.Next(prenoms.Length)];
    var nom = noms[rnd.Next(noms.Length)];

    var createdAt = DateTime.SpecifyKind(
        DateTime.Now.AddDays(-rnd.Next(30, 300)),
        DateTimeKind.Utc
    );

    var status = rnd.Next(0, 4) == 0   // 25% bloqué
        ? AccountStatus.Bloque
        : AccountStatus.Actif;

    DateTime? unblockDate = status == AccountStatus.Bloque
        ? DateTime.SpecifyKind(createdAt.AddDays(rnd.Next(5, 20)), DateTimeKind.Utc)
        : null;

    var account = new Account
    {
        AccountNumber = $"C{rnd.Next(10000000, 99999999)}", // numéro unique dynamique
        HolderName = $"{prenom} {nom}",
        Type = rnd.Next(0, 2) == 0 ? AccountType.Epargne : AccountType.Cheque,
        CurrentBalance = 0,
        CreatedAt = createdAt,
        Status = status,
        UnblockDate = unblockDate
    };

    accounts.Add(account);
}


            context.Accounts.AddRange(accounts);
            context.SaveChanges();

            int transactionCode = 1000;

            foreach (var acc in accounts)
            {
                decimal balance = 0m;
                var startDate = acc.CreatedAt;

                for (int i = 0; i < 15; i++)
                {
                    var isDeposit = i == 0 || rnd.Next(0, 2) == 0;
                    var type = isDeposit ? TransactionType.Depot : TransactionType.Retrait;

                    decimal amount = rnd.Next(1, 10) * 50000; // 50 000 – 500 000

                    if (type == TransactionType.Retrait && balance - amount < 0)
                    {
                        type = TransactionType.Depot;
                    }

                    if (type == TransactionType.Depot)
                        balance += amount;
                    else
                        balance -= amount;

                    var tx = new Transaction
                    {
                        Code = $"T{transactionCode++}",
                        Date = DateTime.SpecifyKind(
                        startDate.AddDays(rnd.Next(0, 60)),
                        DateTimeKind.Utc
                    ),

                        Type = type,
                        Amount = amount,
                        BalanceAfter = balance,
                        Description = type == TransactionType.Depot
                            ? "Dépôt automatique"
                            : "Retrait automatique",
                        AccountId = acc.Id
                    };

                    context.Transactions.Add(tx);
                    acc.CurrentBalance = balance;
                }
            }

            context.SaveChanges();
        }
    }
}
