using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Application.Common.Models;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using ElectroPi.TaskManager.Domain.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Application.Tasks.Queries.GetAllTasks;

/// <summary>Paged task list with the required status filter, plus optional project filter and sort.</summary>
public class GetAllTasksQuery : PaginationQuery, IRequest<PagedResult<TaskDto>>
{
    public TaskItemStatus? Status { get; init; }

    public Guid? ProjectId { get; init; }

    /// <summary>One of: dueDate, dueDate_desc, title, createdAt, createdAt_desc (default createdAt_desc).</summary>
    public string? Sort { get; init; }
}

public class GetAllTasksQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAllTasksQuery, PagedResult<TaskDto>>
{
    public async Task<PagedResult<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var query = db.Tasks.AsNoTracking();

        if (request.Status is not null)
        {
            query = query.Where(t => t.Status == request.Status);
        }

        if (request.ProjectId is not null)
        {
            query = query.Where(t => t.ProjectId == request.ProjectId);
        }

        query = ApplySort(query, request.Sort);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TaskDto(
                t.Id, t.Title, t.Description, t.Status.ToString(),
                t.DueDate, t.ProjectId, t.CreatedAt, t.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskDto>(items, request.Page, request.PageSize, totalCount);
    }

    private static IQueryable<TaskItem> ApplySort(IQueryable<TaskItem> query, string? sort) => sort switch
    {
        "dueDate" => query.OrderBy(t => t.DueDate ?? DateTime.MaxValue),
        "dueDate_desc" => query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
        "title" => query.OrderBy(t => t.Title),
        "createdAt" => query.OrderBy(t => t.CreatedAt),
        _ => query.OrderByDescending(t => t.CreatedAt)
    };
}
