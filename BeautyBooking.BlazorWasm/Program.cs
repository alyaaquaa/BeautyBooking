using BeautyBooking.BlazorWasm;
using BeautyBooking.BlazorWasm.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5220")
});

builder.Services.AddScoped<IServiceClientService, ServiceClientService>();
builder.Services.AddScoped<IClientClientService, ClientClientService>();
builder.Services.AddScoped<IEmployeeClientService, EmployeeClientService>();
builder.Services.AddScoped<IReservationClientService, ReservationClientService>();
builder.Services.AddScoped<IPaymentClientService, PaymentClientService>();

await builder.Build().RunAsync();