using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Infrastructure.Services;

/// <summary>
/// In-process implementation of the Tasks→Projects split seam. Runs a cheap existence query.
/// If Projects were ever extracted into its own service, only this class would change — it would
/// call the Projects API or read a locally cached projection instead of hitting the DB directly.
/// </summary>
public class ProjectChecker(AppDbContext db) : IProjectChecker
{
    public Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken = default) =>
        db.Projects.AsNoTracking().AnyAsync(p => p.Id == projectId, cancellationToken);
}
