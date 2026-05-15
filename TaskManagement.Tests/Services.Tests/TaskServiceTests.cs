namespace TaskManagement.Tests.Services.Tests;

using TaskManagement.Dtos;
using TaskManagement.Exceptions;
using TaskManagement.Models;
using TaskManagement.Repositories;
using TaskManagement.Services;

public class TaskServiceTests
{
    [Fact]
    public async Task CreateTask_ReturnsCreatedTask()
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Service Task",
            Description = "Service description.",
            CreatedAt = DateTime.UtcNow
        };

        var repository = new FakeTaskRepository(createResult: task);
        var service = new TaskService(repository);

        var result = await service.CreateTask(new CreateTaskDto
        {
            Title = "Service Task",
            Description = "Service description."
        });

        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal(task.Title, result.Title);
    }

    [Fact]
    public async Task CreateTask_ThrowsInvalidOperationException_WhenRepositoryReturnsNull()
    {
        var repository = new FakeTaskRepository(createResult: null);
        var service = new TaskService(repository);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateTask(new CreateTaskDto
        {
            Title = "Missing Task",
            Description = "This task should not be created."
        }));
    }

    [Fact]
    public async Task DeleteTask_ThrowsTaskNotFoundException_WhenTaskDoesNotExist()
    {
        var repository = new FakeTaskRepository(deleteResult: false);
        var service = new TaskService(repository);

        await Assert.ThrowsAsync<TaskNotFoundException>(() => service.DeleteTask(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetTask_ThrowsTaskNotFoundException_WhenTaskDoesNotExist()
    {
        var repository = new FakeTaskRepository(getResult: null);
        var service = new TaskService(repository);

        await Assert.ThrowsAsync<TaskNotFoundException>(() => service.GetTask(Guid.NewGuid()));
    }

    private class FakeTaskRepository : ITaskRepository
    {
        private readonly TaskItem? getResult;
        private readonly TaskItem? createResult;
        private readonly bool deleteResult;

        public FakeTaskRepository(TaskItem? getResult = null, TaskItem? createResult = null, bool deleteResult = true)
        {
            this.getResult = getResult;
            this.createResult = createResult;
            this.deleteResult = deleteResult;
        }

        public Task<TaskItem?> CreateTask(CreateTaskDto taskItem)
        {
            return Task.FromResult(createResult);
        }

        public Task<bool> DeleteTask(Guid id)
        {
            return Task.FromResult(deleteResult);
        }

        public Task<IReadOnlyCollection<TaskItem>> GetAllTasks(bool? isCompleted)
        {
            return Task.FromResult<IReadOnlyCollection<TaskItem>>(Array.Empty<TaskItem>());
        }

        public Task<TaskItem?> GetTask(Guid id)
        {
            return Task.FromResult(getResult);
        }

        public Task<TaskItem?> UpdateTask(Guid id, TaskItem taskItem)
        {
            return Task.FromResult<TaskItem?>(null);
        }
    }
}
