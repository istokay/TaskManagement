using TaskManagement.Dtos;
using TaskManagement.Exceptions;
using TaskManagement.Models;
using TaskManagement.Repositories;

namespace TaskManagement.Services;

public class TaskService(ITaskRepository taskRepository) : ITaskService
{
    public async Task<TaskItem> CreateTask(CreateTaskDto taskItem)
    {
        var result = await taskRepository.CreateTask(taskItem) ?? throw new InvalidOperationException();
        return result;
    }
    public async Task DeleteTask(Guid id)
    {
        var deleted = await taskRepository.DeleteTask(id);

        if (deleted == false)
        {
            throw new TaskNotFoundException(id);
        }
    }
    public async Task<TaskItem> GetTask(Guid id)
    {
        var result = await taskRepository.GetTask(id);

        if (result == null)
        {
            throw new TaskNotFoundException(id);
        }
        return result;
    }
    public async Task<IReadOnlyCollection<TaskItem>> GetAllTasks(bool? isCompleted)
    {
        throw new NotImplementedException();
    }
    public async Task<TaskItem> UpdateTask(Guid id, TaskItem taskItem)
    {
        throw new NotImplementedException();
    }
}