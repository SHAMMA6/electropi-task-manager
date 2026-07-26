using ElectroPi.TaskManager.Application.Common.Models;
using ElectroPi.TaskManager.Application.Tasks.Commands.ChangeTaskStatus;
using ElectroPi.TaskManager.Application.Tasks.Commands.CreateTask;
using ElectroPi.TaskManager.Application.Tasks.Commands.DeleteTask;
using ElectroPi.TaskManager.Application.Tasks.Commands.UpdateTask;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using ElectroPi.TaskManager.Application.Tasks.Queries.GetAllTasks;
using ElectroPi.TaskManager.Application.Tasks.Queries.GetTaskById;
using ElectroPi.TaskManager.Domain.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectroPi.TaskManager.Api.Controllers;

[ApiController]
[Route("api/tasks")]
[Produces("application/json")]
public class TasksController(ISender sender) : ControllerBase
{
    /// <summary>List tasks (paged, filter by status and/or project, optional sort).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetAll(
        [FromQuery] GetAllTasksQuery query, CancellationToken ct)
        => Ok(await sender.Send(query, ct));

    /// <summary>Get a single task by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await sender.Send(new GetTaskByIdQuery(id), ct));

    /// <summary>Create a task under a project.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> Create(CreateTaskCommand command, CancellationToken ct)
    {
        var created = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Full update of a task.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> Update(Guid id, UpdateTaskRequest body, CancellationToken ct)
        => Ok(await sender.Send(new UpdateTaskCommand(id, body.Title, body.Description, body.Status, body.DueDate), ct));

    /// <summary>Change only a task's status — drives the Kanban drag-and-drop.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> ChangeStatus(Guid id, ChangeTaskStatusRequest body, CancellationToken ct)
        => Ok(await sender.Send(new ChangeTaskStatusCommand(id, body.Status), ct));

    /// <summary>Delete a task.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteTaskCommand(id), ct);
        return NoContent();
    }
}

/// <summary>Request body for a full task update (id comes from the route).</summary>
public record UpdateTaskRequest(string Title, string? Description, TaskItemStatus Status, DateTime? DueDate);

/// <summary>Request body for a status-only change.</summary>
public record ChangeTaskStatusRequest(TaskItemStatus Status);
