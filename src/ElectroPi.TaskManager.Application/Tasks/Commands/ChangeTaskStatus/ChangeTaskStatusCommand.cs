using ElectroPi.TaskManager.Application.Common.Exceptions;
using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using ElectroPi.TaskManager.Domain.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Application.Tasks.Commands.ChangeTaskStatus;

/// <summary>
/// Single-field status change — the endpoint the Kanban drag-and-drop calls. Kept deliberately
/// narrow so the frontend can move a card with a one-field, optimistic PATCH.
/// </summary>
public record ChangeTaskStatusCommand(Guid Id, TaskItemStatus Status) : IRequest<TaskDto>;

public class ChangeTaskStatusCommandValidator : AbstractValidator<ChangeTaskStatusCommand>
{
    public ChangeTaskStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}

public class ChangeTaskStatusCommandHandler(IAppDbContext db) : IRequestHandler<ChangeTaskStatusCommand, TaskDto>
{
    public async Task<TaskDto> Handle(ChangeTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
