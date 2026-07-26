using ElectroPi.TaskManager.Application.Common.Exceptions;
using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using ElectroPi.TaskManager.Domain.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Application.Tasks.Queries.GetTaskById;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskDto>;

public class GetTaskByIdQueryHandler(IAppDbContext db) : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            .Select(t => new TaskDto(
                t.Id, t.Title, t.Description, t.Status.ToString(),
                t.DueDate, t.ProjectId, t.CreatedAt, t.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        return task;
    }
}
