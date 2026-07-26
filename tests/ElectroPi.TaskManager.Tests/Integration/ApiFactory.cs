using ElectroPi.TaskManager.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace ElectroPi.TaskManager.Tests.Integration;

/// <summary>
/// Boots the real API in-process (WebApplicationFactory) but swaps SQL Server for a private
/// SQLite in-memory database. A single kept-open connection keeps the schema alive for the
/// lifetime of the factory. The "Testing" environment disables the startup migrate+seed, and we
/// create the schema ourselves with EnsureCreated().
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Drop every AppDbContext registration wired up by AddInfrastructure. In EF Core 9 that
            // includes the IDbContextOptionsConfiguration<AppDbContext> that carries UseSqlServer —
            // if it survives, both SqlServer and Sqlite providers get applied to the same context.
            var toRemove = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                d.ServiceType == typeof(AppDbContext) ||
                (d.ServiceType.IsGenericType &&
                 d.ServiceType.GetGenericTypeDefinition().Name.StartsWith("IDbContextOptionsConfiguration")) ||
                d.ServiceType.FullName == "Microsoft.EntityFrameworkCore.Storage.IDbConnectionInterceptor")
                .ToList();

            foreach (var descriptor in toRemove)
            {
                services.Remove(descriptor);
            }

            // ...and point AppDbContext at the shared SQLite in-memory connection instead.
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
