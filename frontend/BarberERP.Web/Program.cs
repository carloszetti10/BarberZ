using BarberERP.Web.Components;
using BarberERP.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var urlApi = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5000";

builder.Services.AddTransient<CookieCredenciaisHandler>();

builder.Services.AddHttpClient<AutenticacaoApiService>(client =>
{
    client.BaseAddress = new Uri(urlApi);
})
.AddHttpMessageHandler<CookieCredenciaisHandler>();

builder.Services.AddHttpClient<UsuariosApiService>(client =>
{
    client.BaseAddress = new Uri(urlApi);
})
.AddHttpMessageHandler<CookieCredenciaisHandler>();

await builder.Build().RunAsync();
