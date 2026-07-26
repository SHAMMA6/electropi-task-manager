using ElectroPi.TaskManager.Api.Extensions;
using ElectroPi.TaskManager.Application;
using ElectroPi.TaskManager.Infrastructure;
using ElectroPi.TaskManager.Infrastructure.Persistence;
using ElectroPi.TaskManager.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

// Bootstrap logger so failures during startup are still captured.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day));

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddApiServices(builder.Configuration);

    var app = builder.Build();

    // Apply migrations and seed demo data on startup. This is a deliberate demo convenience so
    // the local run and the live URL are both populated instantly; in real prod, migrations would
    // run as a separate, gated deployment step. Integration tests supply their own SQLite schema,
    // so the "Testing" environment opts out.
    if (!app.Environment.IsEnvironment("Testing"))
    {
        await MigrateAndSeedAsync(app);
    }

    app.UseExceptionHandler();
    app.UseSerilogRequestLogging();

    // OpenAPI JSON at /openapi/v1.json, rendered by Scalar at /scalar.
    app.MapOpenApi();
    app.MapScalarApiReference(options => options
        .WithTitle("ElectroPi Task Manager API")
        .WithTheme(ScalarTheme.Purple));

    app.UseCors(ApiServiceRegistration.SpaCorsPolicy);

    app.MapControllers();
    app.MapHealthChecks("/health");

    // Convenience redirect so the root URL lands on the API docs.
    app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

    app.Run();
}
// Don't swallow the control-flow exceptions the host/WebApplicationFactory use to stop the
// entry point (e.g. during integration tests) — only genuine startup failures are fatal.
catch (Exception ex) when (ex is not Microsoft.Extensions.Hosting.HostAbortedException
    && ex.GetType().Name != "StopTheHostException")
{
    Log.Fatal(ex, "Application terminated unexpectedly during startup.");
}
finally
{
    Log.CloseAndFlush();
}

static async Task MigrateAndSeedAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    logger.LogInformation("Applying database migrations...");
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, logger);
}

// Exposed so the integration test project (Phase 3) can host the API via WebApplicationFactory.
public partial class Program;
