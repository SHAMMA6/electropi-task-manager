using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Application.Common.Models;
using ElectroPi.TaskManager.Application.Projects.Dtos;
using ElectroPi.TaskManager.Domain.Projects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Application.Projects.Queries.GetAllProjects;

/// <summary>Paged list of projects with optional free-text search and sort.</summary>
public class GetAllProjectsQuery : PaginationQuery, IRequest<PagedResult<ProjectDto>>
{
    public string? Search { get; init; }

    /// <summary>One of: name, name_desc, createdAt, createdAt_desc (default createdAt_desc).</summary>
    public string? Sort { get; init; }
}

public class GetAllProjectsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAllProjectsQuery, PagedResult<ProjectDto>>
{
    public async Task<PagedResult<ProjectDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Projects.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                (p.Description != null && p.Description.Contains(term)));
        }

        query = ApplySort(query, request.Sort);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.CreatedAt, p.Tasks.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProjectDto>(items, request.Page, request.PageSize, totalCount);
    }

    private static IQueryable<Project> ApplySort(IQueryable<Project> query, string? sort) => sort switch
    {
        "name" => query.OrderBy(p => p.Name),
        "name_desc" => query.OrderByDescending(p => p.Name),
        "createdAt" => query.OrderBy(p => p.CreatedAt),
        _ => query.OrderByDescending(p => p.CreatedAt)
    };
}
