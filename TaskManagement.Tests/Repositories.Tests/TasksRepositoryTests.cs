namespace TaskManagement.Tests.Repositories.Tests;

using Microsoft.EntityFrameworkCore;
using TaskManagement.Dtos;
using TaskManagement.Models;
using TaskManagement.Repositories;
public class TasksRepositoryTests
{

    [Fact]
    public async Task CreateTask_ReturnsCreatedTask()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "CreateTask_ReturnsCreatedTask")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);
        var createTaskDto = new CreateTaskDto
        {
            Title = "Test Task",
            Description = "This is a test task."
        };

        // Act
        var result = await repository.CreateTask(createTaskDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createTaskDto.Title, result.Title);
        Assert.Equal(createTaskDto.Description, result.Description);
    }

    [Fact]
    public async Task DeleteTask_RemovesTask()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "DeleteTask_RemovesTask")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);
        // Arrange
        var createTaskDto = new CreateTaskDto
        {
            Title = "Test Task",
            Description = "This is a test task."
        };

        // Act
        var created = await repository.CreateTask(createTaskDto);
        var isDeleted = await repository.DeleteTask(created!.Id);

        // Assert
        Assert.True(isDeleted);
        Assert.Null(context.TaskItems.SingleOrDefault(t => t.Id == created.Id));
    }

    [Fact]
    public async Task GetTask_ReturnsTask()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "GetTask_ReturnsTask")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);
        // Arrange
        var createTaskDto = new CreateTaskDto
        {
            Title = "Test Task",
            Description = "This is a test task."
        };

        // Act
        var created = await repository.CreateTask(createTaskDto);
        var result = await repository.GetTask(created!.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(created.Title, result.Title);
        Assert.Equal(created.Description, result.Description);
    }

    [Fact]
    public async Task GetAllTasks_ReturnsTasks()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "GetAllTasks_ReturnsTasks")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);
        // Arrange
        var createTaskDto = new CreateTaskDto
        {
            Title = "Test Task",
            Description = "This is a test task."
        };
        var createTaskDto2 = new CreateTaskDto
        {
            Title = "Test Task 2",
            Description = "This is another test task."
        };

        // Act
        var created = await repository.CreateTask(createTaskDto);
        var created2 = await repository.CreateTask(createTaskDto2);
        var result = await repository.GetAllTasks();

        // Assert
        Assert.NotNull(result);
        Assert.Contains(result, t => t.Id == created!.Id &&
                                t.Title == created!.Title &&
                                t.Description == created!.Description);
        Assert.Contains(result, t => t.Id == created2!.Id &&
                                t.Title == created2!.Title &&
                                t.Description == created2!.Description);
    }

    [Fact]
    public async Task DeleteTask_ReturnsFalse_WhenTaskDoesNotExist()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "DeleteTask_ReturnsFalse_WhenTaskDoesNotExist")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);

        var result = await repository.DeleteTask(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task GetTask_ReturnsNull_WhenTaskDoesNotExist()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "GetTask_ReturnsNull_WhenTaskDoesNotExist")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);

        var result = await repository.GetTask(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTask_UpdatesExistingTask()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "UpdateTask_UpdatesExistingTask")
            .Options;

        using var context = new TaskDbContext(options);
        var repository = new TaskRepository(context);

        var createTaskDto = new CreateTaskDto
        {
            Title = "Initial Task",
            Description = "Initial description."
        };

        var created = await repository.CreateTask(createTaskDto);
        var updatedTask = new TaskItem
        {
            Id = created!.Id,
            Title = "Updated Task",
            Description = "Updated description.",
            CreatedAt = created.CreatedAt
        };

        var result = await repository.UpdateTask(created.Id, updatedTask);

        Assert.NotNull(result);
        Assert.Equal("Updated Task", result.Title);
        Assert.Equal("Updated description.", result.Description);

        var persisted = await context.TaskItems.SingleAsync(t => t.Id == created.Id);
        Assert.Equal("Updated Task", persisted.Title);
        Assert.Equal("Updated description.", persisted.Description);
    }

    [Fact]
    public async Task GetAllTasks_ReturnsOnlyCompletedTasks_WhenIsCompletedTrue()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: "GetAllTasks_ReturnsOnlyCompletedTasks_WhenIsCompletedTrue")
            .Options;

        using var context = new TaskDbContext(options);
        await context.AddAsync(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Completed Task",
            Description = "Completed task description.",
            IsCompleted = true,
            CreatedAt = DateTime.UtcNow.AddMinutes(-10)
        });
        await context.AddAsync(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Open Task",
            Description = "Open task description.",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var repository = new TaskRepository(context);
        var result = await repository.GetAllTasks(true);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.All(result, task => Assert.True(task.IsCompleted));
        Assert.Equal("Completed Task", result.First().Title);
    }
}
