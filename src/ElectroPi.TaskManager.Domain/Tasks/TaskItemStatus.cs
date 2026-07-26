namespace ElectroPi.TaskManager.Domain.Tasks;

/// <summary>
/// Task lifecycle status. Named <c>TaskItemStatus</c> (not <c>TaskStatus</c>) to avoid
/// clashing with <see cref="System.Threading.Tasks.TaskStatus"/>. Persisted as a string
/// (see the EF configuration) so the DB stays readable and robust to enum reordering.
/// </summary>
public enum TaskItemStatus
{
    ToDo = 0,
    InProgress = 1,
    Done = 2
}
