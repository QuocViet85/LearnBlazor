
using Data;
using Microsoft.EntityFrameworkCore;
using TodoList.Model;
using TodoList.Model.SeedWork;

namespace Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TodoListDbContext _context;
    public TaskRepository(TodoListDbContext context)
    {
        _context = context;
    }
    public async Task<Entities.Task> Create(Entities.Task task)
    {
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<Entities.Task> Delete(Entities.Task task)
    {
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<Entities.Task> GetById(Guid id)
    {
        return await _context.Tasks.Where(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<PagedList<Entities.Task>> GetTaskList(TaskListSearch taskListSearch)
    {
        var query = _context.Tasks
            .Include(t => t.Assignee)
            .AsQueryable();

        if (!string.IsNullOrEmpty(taskListSearch.Name))
        {
            query = query.Where(t => t.Name.Contains(taskListSearch.Name));
        }
        if (taskListSearch.AssigneeId.HasValue)
        {
            query = query.Where(t => t.AssigneeId == taskListSearch.AssigneeId);
        }
        if (taskListSearch.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == taskListSearch.Priority);
        }

        int count = await query.CountAsync();
        List<Entities.Task> data = await query
            .OrderByDescending(t => t.CreatedDate)
            .Skip((taskListSearch.PageNumber - 1) * taskListSearch.PageSize)
            .Take(taskListSearch.PageSize)
            .ToListAsync();

        return new PagedList<Entities.Task>(data, count, taskListSearch.PageNumber, taskListSearch.PageSize);
    }

    public async Task<PagedList<Entities.Task>> GetTaskListByUserId(Guid userId, TaskListSearch taskListSearch)
    {
        var query = _context.Tasks
            .Where(t => t.AssigneeId == userId)
            .Include(t => t.Assignee)
            .AsQueryable();

        if (!string.IsNullOrEmpty(taskListSearch.Name))
        {
            query = query.Where(t => t.Name.Contains(taskListSearch.Name));
        }
        if (taskListSearch.AssigneeId.HasValue)
        {
            query = query.Where(t => t.AssigneeId == taskListSearch.AssigneeId);
        }
        if (taskListSearch.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == taskListSearch.Priority);
        }

        int count = await query.CountAsync();
        List<Entities.Task> data = await query
            .OrderByDescending(t => t.CreatedDate)
            .Skip((taskListSearch.PageNumber - 1) * taskListSearch.PageSize)
            .Take(taskListSearch.PageSize)
            .ToListAsync();

        return new PagedList<Entities.Task>(data, count, taskListSearch.PageNumber, taskListSearch.PageSize);
    }

    public async Task<Entities.Task> Update(Entities.Task task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }
}