namespace ElectroPi.TaskManager.Tests.Integration;

// Lightweight mirrors of the API responses for typed assertions. Status is a string, matching
// the API's TaskDto (the enum is serialised by name), so no enum converter is needed here.

public record ProjectResponse(Guid Id, string Name, string? Description, DateTime CreatedAt, int TaskCount);

public record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTime? DueDate,
    Guid ProjectId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record PagedResponse<T>(List<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);
