namespace ElectroPi.TaskManager.Application.Common.Interfaces;

/// <summary>
/// The split seam between the Tasks and Projects modules. The Tasks module never touches
/// Projects internals; it only asks "does this project exist?" through this interface.
/// <para>
/// Today the Infrastructure implementation runs an in-process EF query. If the modules were
/// ever split into independent services, this single call becomes an HTTP request or a read
/// from a locally cached projection of published project events — nothing else in Tasks changes.
/// </para>
/// </summary>
public interface IProjectChecker
{
    Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken = default);
}
