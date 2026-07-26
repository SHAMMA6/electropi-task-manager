namespace ElectroPi.TaskManager.Application.Common.Exceptions;

/// <summary>
/// Thrown when a requested aggregate does not exist. Mapped to HTTP 404 by the global
/// exception handler in the API layer.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string name, object key)
        : base($"{name} with id '{key}' was not found.")
    {
    }
}
