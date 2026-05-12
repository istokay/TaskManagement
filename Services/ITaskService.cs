using TaskManagement.Dtos;
using TaskManagement.Models;

namespace TaskManagement.Services;

public interface ITaskService
{
    public Task<IReadOnlyCollection<TaskItem>> GetAllTasks(bool? isCompleted);
    public Task<TaskItem> GetTask(Guid id);
    public Task<TaskItem> CreateTask(CreateTaskDto taskItem);
    public Task<TaskItem> UpdateTask(Guid id, TaskItem taskItem);
    public Task DeleteTask(Guid id);
}