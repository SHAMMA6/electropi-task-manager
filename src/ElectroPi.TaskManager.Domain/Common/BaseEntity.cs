namespace ElectroPi.TaskManager.Domain.Common;

/// <summary>
/// Base type for all persisted entities. Guid keys keep the "split-ready" story clean:
/// no cross-service identity coordination is needed if a module is later extracted.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; }
}
