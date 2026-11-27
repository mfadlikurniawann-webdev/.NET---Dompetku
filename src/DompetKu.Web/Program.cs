using DompetKu.Core.Abstractions;
using DompetKu.Core.Services;
using DompetKu.Web;
using DompetKu.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ---- Infrastruktur browser ----
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddScoped<BrowserInterop>();
builder.Services.AddScoped<ToastService>();

// ---- Penyimpanan: implementasi localStorage untuk interface dari Core ----
builder.Services.AddScoped<ITransactionRepository, LocalStorageTransactionRepository>();
builder.Services.AddScoped<IBudgetRepository, LocalStorageBudgetRepository>();

// ---- Logika bisnis (Core) ----
// UI hanya mengenal service ini; service hanya mengenal interface repository.
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<DataTransferService>();
builder.Services.AddScoped<SampleDataSeeder>();

await builder.Build().RunAsync();
