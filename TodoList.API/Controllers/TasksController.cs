using Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Repositories;
using TodoList.API.Extensions;
using TodoList.Model;
using TodoList.Model.SeedWork;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private ITaskRepository _taskRepo;
    public TasksController(ITaskRepository taskRepo)
    {
        _taskRepo = taskRepo;
    }
    

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] TaskListSearch taskListSearch)
    {
        PagedList<Entities.Task> pagedListTask = await _taskRepo.GetTaskList(taskListSearch);
        List<TaskDto> taskDtos = pagedListTask.Items.Select(t => new TaskDto()
        {
            Id = t.Id,
            Name = t.Name,
            Priority = t.Priority,
            Status = t.Status,      
            CreatedDate = t.CreatedDate,
            AssigneeName = t.Assignee != null ? t.Assignee.FirstName + " " + t.Assignee.LastName : ""
        }).ToList();

        return Ok(
                new PagedList<TaskDto>(
                    taskDtos, 
                    pagedListTask.MetaData.TotalCount, 
                    pagedListTask.MetaData.CurrentPage, 
                    pagedListTask.MetaData.PageSize)
            );
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetByAssigneeId([FromQuery] TaskListSearch taskListSearch)
    {
        string userId = User.GetUserId();
        if (string.IsNullOrEmpty(userId)) return BadRequest();
        PagedList<Entities.Task> pagedListTask = await _taskRepo.GetTaskListByUserId(Guid.Parse(userId), taskListSearch);
        List<TaskDto> taskDtos = pagedListTask.Items.Select(t => new TaskDto()
        {
            Id = t.Id,
            Name = t.Name,
            Priority = t.Priority,
            Status = t.Status,
            CreatedDate = t.CreatedDate,
            AssigneeName = t.Assignee != null ? t.Assignee.FirstName + " " + t.Assignee.LastName : ""
        }).ToList();

        return Ok(
                new PagedList<TaskDto>(
                    taskDtos,
                    pagedListTask.MetaData.TotalCount,
                    pagedListTask.MetaData.CurrentPage,
                    pagedListTask.MetaData.PageSize)
            );
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] TaskCreateRequest request)
    {
        if (ModelState.IsValid)
        {
            var t = await _taskRepo.Create(new Entities.Task()
            {
                Name = request.Name,
                Priority = request.Priority,
                Status = Enum.Status.Open,
                CreatedDate = DateTime.Now,
                Id = Guid.NewGuid(),
            });
            return CreatedAtAction(nameof(GetById), new {id = t.Id}, t);
        }
        else
        {
            return BadRequest(ModelState);
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var t = await _taskRepo.GetById(id);
        if (t == null)
        {
            return NotFound($"{id} is not found");
        }
        return Ok(new TaskDto()
        {
            Id = t.Id,
            Name = t.Name,
            Status = t.Status,
            AssigneeId = t.AssigneeId,
            Priority = t.Priority,
            CreatedDate = t.CreatedDate,
        });
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Update(Guid id, [FromBody] TaskUpdateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existedTask = await _taskRepo.GetById(id);
        if (existedTask == null) return NotFound($"{id} is not found");
        existedTask.Name = request.Name;
        existedTask.Priority = request.Priority;
        existedTask.Status = request.Status;

        var t = await _taskRepo.Update(existedTask);

        return Ok(new TaskDto()
        {
            Id = t.Id,
            Name = t.Name,
            Status = t.Status,
            AssigneeId = t.AssigneeId,
            Priority = t.Priority,
            CreatedDate = t.CreatedDate,
        });
    }

    [HttpPut("assign/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> AssignTask(Guid id, [FromBody] AssignTaskRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existedTask = await _taskRepo.GetById(id);
        if (existedTask == null) return NotFound($"{id} is not found");
        existedTask.AssigneeId = request.UserId;

        var t = await _taskRepo.Update(existedTask);

        return Ok(new TaskDto()
        {
            Id = t.Id,
            Name = t.Name,
            Status = t.Status,
            AssigneeId = t.AssigneeId,
            Priority = t.Priority,
            CreatedDate = t.CreatedDate,
        });
    }

    [HttpDelete("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var task = await _taskRepo.GetById(id);
        if (task == null)
        {
            return NotFound($"{id} is not found");
        }

        task = await _taskRepo.Delete(task);
        return Ok(new TaskDto()
        {
            Id = task.Id,
            Name = task.Name,
            Status = task.Status,
            AssigneeId = task.AssigneeId,
            Priority = task.Priority,
            CreatedDate = task.CreatedDate,
        });
    }
}