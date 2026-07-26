using ElectroPi.TaskManager.Application.Common.Models;
using ElectroPi.TaskManager.Application.Projects.Commands.CreateProject;
using ElectroPi.TaskManager.Application.Projects.Commands.DeleteProject;
using ElectroPi.TaskManager.Application.Projects.Commands.UpdateProject;
using ElectroPi.TaskManager.Application.Projects.Dtos;
using ElectroPi.TaskManager.Application.Projects.Queries.GetAllProjects;
using ElectroPi.TaskManager.Application.Projects.Queries.GetProjectById;
using ElectroPi.TaskManager.Application.Projects.Queries.GetProjectTasks;
using ElectroPi.TaskManager.Application.Tasks.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectroPi.TaskManager.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Produces("application/json")]
public class ProjectsController(ISender sender) : ControllerBase
{
    /// <summary>List projects (paged, optional search and sort).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProjectDto>>> GetAll(
        [FromQuery] GetAllProjectsQuery query, CancellationToken ct)
        => Ok(await sender.Send(query, ct));

    /// <summary>Get a single project by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await sender.Send(new GetProjectByIdQuery(id), ct));

    /// <summary>Get every task belonging to a project.</summary>
    [HttpGet("{id:guid}/tasks")]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> GetTasks(Guid id, CancellationToken ct)
        => Ok(await sender.Send(new GetProjectTasksQuery(id), ct));

    /// <summary>Create a project.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectCommand command, CancellationToken ct)
    {
        var created = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update a project.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> Update(Guid id, UpdateProjectRequest body, CancellationToken ct)
        => Ok(await sender.Send(new UpdateProjectCommand(id, body.Name, body.Description), ct));

    /// <summary>Delete a project (cascades its tasks).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteProjectCommand(id), ct);
        return NoContent();
    }
}

/// <summary>Request body for updating a project (the id comes from the route).</summary>
public record UpdateProjectRequest(string Name, string? Description);
