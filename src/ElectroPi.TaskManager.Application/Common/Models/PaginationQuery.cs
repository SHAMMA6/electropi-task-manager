namespace ElectroPi.TaskManager.Application.Common.Models;

/// <summary>
/// Shared paging inputs. Clamps values defensively so a caller can never request page 0,
/// a negative size, or an unbounded page that would scan the whole table.
/// </summary>
public abstract class PaginationQuery
{
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 10;

    private int _page = 1;
    private int _pageSize = DefaultPageSize;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value switch
        {
            < 1 => DefaultPageSize,
            > MaxPageSize => MaxPageSize,
            _ => value
        };
    }
}
