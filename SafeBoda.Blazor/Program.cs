using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SafeBoda.Blazor;
using ApiServices;
using SafeBoda.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5049/") });


// api Services
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<ITokenStorageService, TokenStorageService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ITripsService, TripsService>();
  




await builder.Build().RunAsync();