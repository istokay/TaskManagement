namespace TaskManagement.Exceptions;

public class TaskNotFoundException : Exception
{
    public Guid Id;

    public TaskNotFoundException(Guid id) : base($"Task with id={id} not found.")
    {
        Id = id;
    }
}