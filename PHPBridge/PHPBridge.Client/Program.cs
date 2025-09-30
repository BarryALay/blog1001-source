using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PHPBridge.Client.Services;

namespace PHPBridge.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
            builder.Services.AddScoped<ServerRequestService>();

            await builder.Build().RunAsync();
        }
    }
}
