using DompetKu.Core.Abstractions;
using DompetKu.Core.Services;
using DompetKu.Web;
using DompetKu.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Dependency Injection: UI hanya kenal TransactionService,
// dan TransactionService hanya kenal interface ITransactionRepository.
builder.Services.AddScoped<ITransactionRepository, LocalStorageTransactionRepository>();
builder.Services.AddScoped<TransactionService>();

await builder.Build().RunAsync();
