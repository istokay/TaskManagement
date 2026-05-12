namespace TaskManagement.Contoller;

using Microsoft.AspNetCore.Mvc;
using TaskManagement.Dtos;
using TaskManagement.Models;
using TaskManagement.Services;

[ApiController]
[Route("api/{controller}")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpGet("{isCompleted:bool}")]
    public async Task<ActionResult<IReadOnlyCollection<TaskItem>>> GetAllTasks(bool? isCompleted)
    {
        return Ok(await taskService.GetAllTasks(isCompleted));
    }
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskItem>> GetTask(Guid id)
    {
        var result = await taskService.GetTask(id);
        return Ok(result);
    }
    [HttpPost()]
    public async Task<ActionResult<TaskItem>> CreateTask(CreateTaskDto taskItem)
    {
        var result = await taskService.CreateTask(taskItem);
        return Ok(result);
    }
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteTask(Guid id)
    {
        await taskService.DeleteTask(id);
        return Ok();
    }
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> UpdateTask(Guid id, TaskItem taskItem)
    {
        var result = await taskService.UpdateTask(id, taskItem);
        return Ok(result);
    }
}