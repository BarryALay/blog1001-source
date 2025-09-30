using PHPBridge.Components;
using PHPBridge.Engine;
using System.Text.Json;

namespace PHPBridge
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveWebAssemblyComponents();

            builder.Services.AddSingleton<ServerState>();

            var app = builder.Build();

            var addr = new
            {
                URLS = app.Urls,
                Args = args,
                ConfigURLS = app.Configuration.GetValue<string>("URLS", "")
            };

            string asJSON = JsonSerializer.Serialize(addr);
            File.WriteAllText("addr.json", asJSON);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

            app.MapAPI();

            app.Run();
        }
    }
}
