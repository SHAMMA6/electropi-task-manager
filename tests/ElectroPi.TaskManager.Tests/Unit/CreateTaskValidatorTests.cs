using ElectroPi.TaskManager.Application.Tasks.Commands.CreateTask;
using ElectroPi.TaskManager.Domain.Tasks;

namespace ElectroPi.TaskManager.Tests.Unit;

public class CreateTaskValidatorTests
{
    private readonly CreateTaskCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_Passes()
    {
        var command = new CreateTaskCommand("Design homepage", null, TaskItemStatus.ToDo, null, Guid.NewGuid());

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    public void Validate_WithTooShortTitle_Fails(string title)
    {
        var command = new CreateTaskCommand(title, null, TaskItemStatus.ToDo, null, Guid.NewGuid());

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateTaskCommand.Title));
    }

    [Fact]
    public void Validate_WithEmptyProjectId_Fails()
    {
        var command = new CreateTaskCommand("Valid title", null, TaskItemStatus.ToDo, null, Guid.Empty);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateTaskCommand.ProjectId));
    }

    [Fact]
    public void Validate_WithTitleOverMaxLength_Fails()
    {
        var command = new CreateTaskCommand(new string('x', 151), null, TaskItemStatus.ToDo, null, Guid.NewGuid());

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateTaskCommand.Title));
    }
}
