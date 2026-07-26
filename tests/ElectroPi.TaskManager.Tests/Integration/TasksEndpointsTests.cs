using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ElectroPi.TaskManager.Tests.Integration;

[Collection("Api")]
public class TasksEndpointsTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetProjectTasks_ReturnsOnlyThatProjectsTasks()
    {
        var projectA = await CreateProjectAsync("Project A");
        var projectB = await CreateProjectAsync("Project B");
        await CreateTaskAsync(projectA.Id, "A-1");
        await CreateTaskAsync(projectA.Id, "A-2");
        await CreateTaskAsync(projectB.Id, "B-1");

        var tasks = await _client.GetFromJsonAsync<List<TaskResponse>>($"/api/projects/{projectA.Id}/tasks");

        Assert.NotNull(tasks);
        Assert.Equal(2, tasks!.Count);
        Assert.All(tasks, t => Assert.Equal(projectA.Id, t.ProjectId));
    }

    [Fact]
    public async Task FilterTasksByStatus_ReturnsOnlyMatchingTasks()
    {
        var project = await CreateProjectAsync("Filter project");
        await CreateTaskAsync(project.Id, "todo one", "ToDo");
        await CreateTaskAsync(project.Id, "in progress one", "InProgress");
        await CreateTaskAsync(project.Id, "done one", "Done");

        var result = await _client.GetFromJsonAsync<PagedResponse<TaskResponse>>(
            $"/api/tasks?projectId={project.Id}&status=InProgress");

        Assert.NotNull(result);
        Assert.Single(result!.Items);
        Assert.Equal("InProgress", result.Items[0].Status);
    }

    [Fact]
    public async Task ChangeStatus_UpdatesTheTaskStatus()
    {
        var project = await CreateProjectAsync("Status project");
        var task = await CreateTaskAsync(project.Id, "move me", "ToDo");

        var patch = await _client.PatchAsJsonAsync($"/api/tasks/{task.Id}/status", new { status = "Done" });
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);

        var updated = await patch.Content.ReadFromJsonAsync<TaskResponse>();
        Assert.NotNull(updated);
        Assert.Equal("Done", updated!.Status);
        Assert.NotNull(updated.UpdatedAt);
    }

    [Fact]
    public async Task CreateTask_ForMissingProject_Returns404()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "orphan task",
            status = "ToDo",
            projectId = Guid.NewGuid(),
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateTask_WithEmptyTitle_Returns400_WithValidationErrors()
    {
        var project = await CreateProjectAsync("Validation project");

        var response = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "",
            status = "ToDo",
            projectId = project.Id,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("Title", out _), "Expected a validation error for 'Title'.");
    }

    private async Task<ProjectResponse> CreateProjectAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name });
        return (await response.Content.ReadFromJsonAsync<ProjectResponse>())!;
    }

    private async Task<TaskResponse> CreateTaskAsync(Guid projectId, string title, string status = "ToDo")
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title, status, projectId });
        return (await response.Content.ReadFromJsonAsync<TaskResponse>())!;
    }
}
