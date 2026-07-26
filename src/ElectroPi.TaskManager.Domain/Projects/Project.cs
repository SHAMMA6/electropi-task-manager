using ElectroPi.TaskManager.Domain.Common;
using ElectroPi.TaskManager.Domain.Tasks;

namespace ElectroPi.TaskManager.Domain.Projects;

/// <summary>
/// A project groups a set of tasks. Aggregate root of the Projects module.
/// </summary>
public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// One-to-many: a project owns its tasks (cascade delete). The navigation is convenient
    /// in the monolith; at a service boundary it would be severed in favour of ProjectId only.
    /// </summary>
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
