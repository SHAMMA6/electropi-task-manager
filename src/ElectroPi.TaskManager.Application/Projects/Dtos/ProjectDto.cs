using ElectroPi.TaskManager.Domain.Projects;

namespace ElectroPi.TaskManager.Application.Projects.Dtos;

/// <summary>Read model for a project, including a lightweight task count for the grid.</summary>
public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    int TaskCount);

public static class ProjectMapping
{
    public static ProjectDto ToDto(this Project project, int taskCount) =>
        new(project.Id, project.Name, project.Description, project.CreatedAt, taskCount);
}
