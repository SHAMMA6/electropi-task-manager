using ElectroPi.TaskManager.Application.Common.Exceptions;
using ElectroPi.TaskManager.Application.Tasks.Commands.ChangeTaskStatus;
using ElectroPi.TaskManager.Domain.Tasks;
using ElectroPi.TaskManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskManager.Tests.Unit;

public class ChangeTaskStatusHandlerTests
{
    private static AppDbContext NewInMemoryDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"change-status-{Guid.NewGuid()}")
            .Options);

    [Fact]
    public async Task Handle_ChangesStatus_AndStampsUpdatedAt()
    {
        await using var db = NewInMemoryDb();
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Move me",
            ProjectId = Guid.NewGuid(),
            Status = TaskItemStatus.ToDo,
            CreatedAt = DateTime.UtcNow,
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var handler = new ChangeTaskStatusCommandHandler(db);
        var result = await handler.Handle(new ChangeTaskStatusCommand(task.Id, TaskItemStatus.Done), default);

        Assert.Equal("Done", result.Status);
        Assert.NotNull(result.UpdatedAt);

        var reloaded = await db.Tasks.FindAsync(task.Id);
        Assert.Equal(TaskItemStatus.Done, reloaded!.Status);
    }

    [Fact]
    public async Task Handle_WhenTaskMissing_ThrowsNotFound()
    {
        await using var db = NewInMemoryDb();
        var handler = new ChangeTaskStatusCommandHandler(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new ChangeTaskStatusCommand(Guid.NewGuid(), TaskItemStatus.Done), default));
    }
}
