using TodoList.Model;
using TodoList.Model.SeedWork;

namespace TodoListBlazorWasm.Services
{
    public interface ITaskApiClient
    {
        Task<PagedList<TaskDto>> GetTaskList(TaskListSearch taskListSearch);

        Task<PagedList<TaskDto>> GetMyTasks(TaskListSearch taskListSearch);

        Task<TaskDto> GetTaskDetail(string id);

        Task<bool> CreateTask(TaskCreateRequest request);

        Task<bool> UpdateTask(string id, TaskUpdateRequest request);

        Task<bool> AssignTask(string id, AssignTaskRequest request);

        Task<bool> DeleteTask(string id);
    }
}
