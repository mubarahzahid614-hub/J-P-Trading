using JPTrading.Client;
using JPTrading.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Address of the backend API (same as in JPTrading.Api launchSettings.json)
const string ApiBaseUrl = "https://localhost:7244";

builder.Services.AddSingleton<TokenStore>();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(ApiBaseUrl) });
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<CurrencyService>();
builder.Services.AddScoped<ShopApi>();
builder.Services.AddScoped<StoreService>(); // old dummy service, removed in Part B5-C

var host = builder.Build();

// Restore the login (if any) before the first page is shown
await host.Services.GetRequiredService<AuthService>().InitializeAsync();

await host.RunAsync();