using ElectroPi.TaskManager.Domain.Projects;
using ElectroPi.TaskManager.Domain.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction the Application layer depends on. Implemented by the EF Core
/// <c>AppDbContext</c> in Infrastructure, keeping the dependency direction inward.
/// </summary>
public interface IAppDbContext
{
    DbSet<Project> Projects { get; }

    DbSet<TaskItem> Tasks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
