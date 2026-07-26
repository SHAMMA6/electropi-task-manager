using ElectroPi.TaskManager.Application.Common.Exceptions;
using ElectroPi.TaskManager.Application.Common.Interfaces;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using ElectroPi.TaskManager.Domain.Tasks;
using FluentValidation;
using MediatR;

namespace ElectroPi.TaskManager.Application.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    string Title,
    string? Description,
    TaskItemStatus Status,
    DateTime? DueDate,
    Guid ProjectId) : IRequest<TaskDto>;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.ProjectId).NotEmpty();
    }
}

/// <summary>
/// Creates a task. Project existence is confirmed through <see cref="IProjectChecker"/> — the
/// module never queries Projects directly, keeping the split seam intact.
/// </summary>
public class CreateTaskCommandHandler(IAppDbContext db, IProjectChecker projectChecker)
    : IRequestHandler<CreateTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        if (!await projectChecker.ExistsAsync(request.ProjectId, cancellationToken))
        {
            throw new NotFoundException(nameof(Domain.Projects.Project), request.ProjectId);
        }

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Status = request.Status,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId,
            CreatedAt = DateTime.UtcNow
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
