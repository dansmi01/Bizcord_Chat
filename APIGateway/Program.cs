using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;

var builder = WebApplication.CreateBuilder(args);

// Read ocelot.json
builder.Configuration
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Logging (console)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add Ocelot
builder.Services
    .AddOcelot(builder.Configuration)
    .AddPolly();

var app = builder.Build();

// Health check endpoint
app.MapGet("/", () => Results.Ok(new { gateway = "ok" }));

await app.UseOcelot(); // Ocelot as terminal middleware
app.Run();