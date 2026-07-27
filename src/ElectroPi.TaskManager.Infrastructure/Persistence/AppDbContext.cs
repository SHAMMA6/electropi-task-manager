using System.Reflection;
using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Domain.Projects;
using ElectroPi.TaskManager.Domain.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    static AppDbContext()
    {
        // Treat DateTime as UTC-agnostic `timestamp without time zone` and accept any DateTimeKind.
        // We store everything in UTC anyway; this avoids Npgsql's strict Kind checks on timestamptz.
        // Set here (a static ctor) so it applies to both the running app and the ef migrations tools.
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up ProjectConfiguration and TaskItemConfiguration in this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
