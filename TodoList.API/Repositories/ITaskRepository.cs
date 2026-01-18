using TodoList.Model;
using TodoList.Model.SeedWork;

namespace Repositories;

public interface ITaskRepository
{
    Task<PagedList<Entities.Task>> GetTaskList(TaskListSearch taskListSearch);

    Task<PagedList<Entities.Task>> GetTaskListByUserId(Guid userId, TaskListSearch taskListSearch);

    Task<Entities.Task> Create(Entities.Task task);

    Task<Entities.Task> Update(Entities.Task task);

    Task<Entities.Task> Delete(Entities.Task task);

    Task<Entities.Task> GetById(Guid id);
}