using TaskManagement.Dtos;
using TaskManagement.Models;

namespace TaskManagement.Repositories;

public interface ITaskRepository
{

    public Task<IReadOnlyCollection<TaskItem>> GetAllTasks(bool? isCompleted);
    public Task<TaskItem?> GetTask(Guid id);
    public Task<TaskItem?> CreateTask(CreateTaskDto taskItem);
    public Task<TaskItem?> UpdateTask(Guid id, TaskItem taskItem);
    public Task<bool> DeleteTask(Guid id);
}