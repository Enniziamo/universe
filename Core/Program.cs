using BlackHoleUniverse.Core;
using BlackHoleUniverse.Web;
using BlackHoleUniverse.Web.Components;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;

var config = new SimulationConfig();

var builder = WebApplication.CreateBuilder(args);

// Ensures framework static assets (including blazor.web.js) are available
// when running with `dotnet run` outside Development/launchSettings.
StaticWebAssetsLoader.UseStaticWebAssets(builder.Environment, builder.Configuration);

builder.Services.AddSingleton(config);
builder.Services.AddSingleton<SimulationService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.WebHost.UseUrls($"http://127.0.0.1:{config.WebPort}");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapGet("/api/state", (SimulationService sim) => Results.Json(sim.Monitor.Current));
app.MapGet("/api/health", (SimulationService sim) => Results.Json(new { status = "ok", tick = sim.Monitor.Current.Tick, age = sim.Monitor.Current.Age }));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Start simulation after app is built.
var simService = app.Services.GetRequiredService<SimulationService>();
simService.Start();

Console.WriteLine("BLACKHOLE UNIVERSE v0.3 (Blazor)");
Console.WriteLine("=================================");
Console.WriteLine($"Web panel: http://127.0.0.1:{config.WebPort}");
Console.WriteLine("Press Ctrl+C to stop.");

app.Lifetime.ApplicationStopping.Register(() =>
{
    Console.WriteLine("Shutting down...");
});

app.Run();
