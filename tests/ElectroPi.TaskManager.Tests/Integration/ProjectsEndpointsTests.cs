using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ElectroPi.TaskManager.Tests.Integration;

[Collection("Api")]
public class ProjectsEndpointsTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateProject_WithValidData_Returns201_AndIsRetrievable()
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new
        {
            name = "Test Project",
            description = "Created by an integration test",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ProjectResponse>();
        Assert.NotNull(created);
        Assert.Equal("Test Project", created!.Name);
        Assert.NotEqual(Guid.Empty, created.Id);

        // The Location header should point at the new resource, which must be retrievable.
        var fetched = await _client.GetFromJsonAsync<ProjectResponse>($"/api/projects/{created.Id}");
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched!.Id);
    }

    [Fact]
    public async Task CreateProject_WithShortName_Returns400_WithValidationErrors()
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "ab" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("Name", out _), "Expected a validation error for 'Name'.");
    }

    [Fact]
    public async Task GetProject_WhenMissing_Returns404_ProblemDetails()
    {
        var response = await _client.GetAsync($"/api/projects/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(404, doc.RootElement.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task DeleteProject_RemovesProject_AndCascadesTasks()
    {
        var project = await CreateProjectAsync("Project to delete");
        var task = await CreateTaskAsync(project.Id, "Task under deleted project");

        var deleteResponse = await _client.DeleteAsync($"/api/projects/{project.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Both the project and its task are gone.
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/projects/{project.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/tasks/{task.Id}")).StatusCode);
    }

    private async Task<ProjectResponse> CreateProjectAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name });
        return (await response.Content.ReadFromJsonAsync<ProjectResponse>())!;
    }

    private async Task<TaskResponse> CreateTaskAsync(Guid projectId, string title)
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title,
            status = "ToDo",
            projectId,
        });
        return (await response.Content.ReadFromJsonAsync<TaskResponse>())!;
    }
}
