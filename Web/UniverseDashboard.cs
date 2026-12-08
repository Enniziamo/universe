using System.Net.Sockets;
using System.Text.Json;
using BlackHoleUniverse.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BlackHoleUniverse.Web;

/// <summary>
/// Simulasyonla ayni surecte calisan, yalnizca localhost'a baglanan
/// kucuk bir canli izleme paneli.
/// </summary>
public sealed class UniverseDashboard : IAsyncDisposable
{
    private readonly SimulationConfig config;
    private readonly UniverseMonitor monitor;

    private WebApplication? application;

    public UniverseDashboard(
        SimulationConfig config,
        UniverseMonitor monitor)
    {
        this.config = config;
        this.monitor = monitor;
    }

    public string? Url { get; private set; }

    public bool IsRunning => application != null;

    public async Task<bool> StartAsync()
    {
        if (!config.EnableWebDashboard)
            return false;

        Exception? lastError = null;

        for (int offset = 0; offset < 10; offset++)
        {
            int port = config.WebPort + offset;
            WebApplication? candidate = null;

            try
            {
                candidate = Build(port);

                await candidate.StartAsync();

                application = candidate;
                Url = $"http://127.0.0.1:{port}";

                return true;
            }
            catch (Exception ex)
                when (ex is IOException or SocketException)
            {
                lastError = ex;

                if (candidate != null)
                    await candidate.DisposeAsync();
            }
            catch (Exception ex)
            {
                lastError = ex;

                if (candidate != null)
                    await candidate.DisposeAsync();

                break;
            }
        }

        Console.WriteLine(
            $"[web] Panel baslatilamadi: {lastError?.Message}");

        return false;
    }

    public async Task StopAsync()
    {
        if (application == null)
            return;

        var running = application;
        application = null;

        try
        {
            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(2));

            await running.StopAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            // Kapanis iki saniyede bitmezse devam et.
        }
        finally
        {
            await running.DisposeAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
    }

    private WebApplication Build(int port)
    {
        var builder = WebApplication.CreateBuilder();

        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        // Configure JSON serialization to use camelCase property names
        // to match the JavaScript expectations in DashboardPage.cs
        builder.Services.Configure<JsonSerializerOptions>(
            options => options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

        builder.WebHost.UseUrls(
            $"http://127.0.0.1:{port}");

        var app = builder.Build();

        app.MapGet(
            "/",
            () => Results.Text(
                DashboardPage.Html,
                "text/html; charset=utf-8"));

        app.MapGet(
            "/api/state",
            () => Results.Json(monitor.Current));

        app.MapGet(
            "/api/health",
            () => Results.Json(new
            {
                status = "ok",
                tick = monitor.Current.Tick,
                age = monitor.Current.Age
            }));

        app.MapGet(
            "/favicon.ico",
            () => Results.NoContent());

        return app;
    }
}
