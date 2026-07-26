namespace ElectroPi.TaskManager.Application.Common.Models;

/// <summary>
/// Envelope returned by every list endpoint so the client can render pagination controls.
/// </summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
