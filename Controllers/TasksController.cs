using Microsoft.AspNetCore.Mvc;
using WorkTimer.Api.Models;

namespace WorkTimer.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks =
    [
        new TaskItem
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Изучить ASP.NET Core",
            Finished = false,
            Time = 0
        },
        new TaskItem
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Подключить Angular",
            Finished = false,
            Time = 0
        }
    ];

    [HttpGet]
    public ActionResult<List<TaskItem>> GetTasks()
    {
        return Ok(Tasks);
    }

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetTask(string id)
    {
        var task = Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> CreateTask(TaskItem task)
    {
        task.Id = Guid.NewGuid().ToString();

        Tasks.Add(task);

        return CreatedAtAction(
            nameof(GetTask),
            new { id = task.Id },
            task
        );
    }
}
