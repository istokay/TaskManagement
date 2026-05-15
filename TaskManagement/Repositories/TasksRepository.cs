using Microsoft.EntityFrameworkCore;
using TaskManagement.Dtos;
using TaskManagement.Models;

namespace TaskManagement.Repositories;

public class TaskRepository(TaskDbContext dbContext) : ITaskRepository
{
    public async Task<TaskItem?> CreateTask(CreateTaskDto taskItem)
    {
        var id = Guid.NewGuid();
        await dbContext.AddAsync(new TaskItem
        {
            Id = id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();

        return await dbContext.TaskItems.SingleOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> DeleteTask(Guid id)
    {
        var isDeleted = true;
        var itemToDelete = await dbContext.TaskItems.SingleOrDefaultAsync(t => t.Id == id);
        if (itemToDelete == null)
            return !isDeleted;

        dbContext.TaskItems.Remove(itemToDelete);

        await dbContext.SaveChangesAsync();
        return isDeleted;
    }

    public async Task<TaskItem?> GetTask(Guid id)
    {
        var result = await dbContext.TaskItems.SingleOrDefaultAsync(t => t.Id == id);

        return result;
    }

    public async Task<IReadOnlyCollection<TaskItem>> GetAllTasks(bool? isCompleted = false)
    {
        if (isCompleted == true)
            return await dbContext.TaskItems.AsNoTracking().Where(ti => ti.IsCompleted == true).OrderBy(ti => ti.CreatedAt).ToListAsync();
        else
            return await dbContext.TaskItems.AsNoTracking().OrderBy(ti => ti.CreatedAt).ToListAsync();
    }

    public async Task<TaskItem?> UpdateTask(Guid id, TaskItem taskItem)
    {
        var taskToUpdate = await dbContext.TaskItems.SingleOrDefaultAsync(ti => ti.Id == id);

        if (taskToUpdate == null)
            return null;

        taskToUpdate.Description = taskItem.Description;
        taskToUpdate.Title = taskItem.Title;

        await dbContext.SaveChangesAsync();

        return taskToUpdate;
    }
}