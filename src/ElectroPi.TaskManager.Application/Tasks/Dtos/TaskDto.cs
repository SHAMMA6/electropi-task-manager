using ElectroPi.TaskManager.Domain.Tasks;

namespace ElectroPi.TaskManager.Application.Tasks.Dtos;

/// <summary>
/// Read model for a task. <see cref="Status"/> is exposed as a string ("ToDo" / "InProgress" /
/// "Done") so the frontend and the stored DB value line up exactly.
/// </summary>
public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTime? DueDate,
    Guid ProjectId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public static class TaskMapping
{
    public static TaskDto ToDto(this TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status.ToString(),
        task.DueDate,
        task.ProjectId,
        task.CreatedAt,
        task.UpdatedAt);
}
