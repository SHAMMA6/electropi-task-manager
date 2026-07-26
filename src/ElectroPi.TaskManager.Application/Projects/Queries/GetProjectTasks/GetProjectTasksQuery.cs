using ElectroPi.TaskManager.Application.Common.Exceptions;
using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Application.Projects.Queries.GetProjectTasks;

/// <summary>All tasks belonging to a single project (the required "tasks for a project" endpoint).</summary>
public record GetProjectTasksQuery(Guid ProjectId) : IRequest<IReadOnlyList<TaskDto>>;

public class GetProjectTasksQueryHandler(IAppDbContext db)
    : IRequestHandler<GetProjectTasksQuery, IReadOnlyList<TaskDto>>
{
    public async Task<IReadOnlyList<TaskDto>> Handle(GetProjectTasksQuery request, CancellationToken cancellationToken)
    {
        var projectExists = await db.Projects
            .AsNoTracking()
            .AnyAsync(p => p.Id == request.ProjectId, cancellationToken);

        if (!projectExists)
        {
            throw new NotFoundException(nameof(Domain.Projects.Project), request.ProjectId);
        }

        return await db.Tasks
            .AsNoTracking()
            .Where(t => t.ProjectId == request.ProjectId)
            .OrderBy(t => t.Status)
            .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(t => t.CreatedAt)
            .Select(t => new TaskDto(
                t.Id, t.Title, t.Description, t.Status.ToString(),
                t.DueDate, t.ProjectId, t.CreatedAt, t.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}
