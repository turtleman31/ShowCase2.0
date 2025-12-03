using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebApp12334;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<WebApp12334.Services.WeatherService>();
builder.Services.AddScoped<WebApp12334.Services.GoogleHomeService>();
builder.Services.AddScoped<WebApp12334.Services.NsApiService>();
builder.Services.AddScoped<WebApp12334.Services.OvApiService>();

await builder.Build().RunAsync();