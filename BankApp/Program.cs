using Microsoft.EntityFrameworkCore;
using BankApp.Data;
using BankApp.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//  Enregistrement du service métier (DIP)
builder.Services.AddScoped<IAccountDetailsService, AccountDetailsService>();

var app = builder.Build();

// SEED APRÈS Build (TRÈS IMPORTANT)
SeedData.Initialize(app.Services);

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Route par défaut
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Accounts}/{action=Details}/{id?}");

app.Run();
