using ElectroPi.TaskManager.Domain.Common;
using ElectroPi.TaskManager.Domain.Projects;

namespace ElectroPi.TaskManager.Domain.Tasks;

/// <summary>
/// A unit of work belonging to a single <see cref="Project"/>. Aggregate root of the Tasks module.
/// </summary>
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;

    public DateTime? DueDate { get; set; }

    public Guid ProjectId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Optional navigation back to the owning project. Not required for the Tasks module to
    /// function — existence is verified through the <c>IProjectChecker</c> seam instead.
    /// </summary>
    public Project? Project { get; set; }
}
