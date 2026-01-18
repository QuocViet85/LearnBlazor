using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;
using TodoList.Model;
using TodoList.Model.SeedWork;

namespace TodoListBlazorWasm.Services
{
    public class TaskApiClient : ITaskApiClient
    {
        private HttpClient _httpClient;

        public TaskApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }  

        public async Task<PagedList<TaskDto>> GetTaskList(TaskListSearch taskListSearch)
        {
            Dictionary<string, string> queryStringParam = new Dictionary<string, string>()
            {
                ["pageNumber"] = taskListSearch.PageNumber.ToString(),
            };

            if (!string.IsNullOrEmpty(taskListSearch.Name))
            {
                queryStringParam.Add("name", taskListSearch.Name);
            }
            if (taskListSearch.AssigneeId.HasValue)
            {
                queryStringParam.Add("assigneeId", taskListSearch.AssigneeId.ToString());
            }
            if (taskListSearch.Priority.HasValue)
            {
                queryStringParam.Add("priority", taskListSearch.Priority.ToString());
            }

            string url = QueryHelpers.AddQueryString("/api/tasks", queryStringParam);

            PagedList<TaskDto> result = await _httpClient.GetFromJsonAsync<PagedList<TaskDto>>(url);

            return result;
        }

        public async Task<PagedList<TaskDto>> GetMyTasks(TaskListSearch taskListSearch)
        {
            Dictionary<string, string> queryStringParam = new Dictionary<string, string>()
            {
                ["pageNumber"] = taskListSearch.PageNumber.ToString(),
            };

            if (!string.IsNullOrEmpty(taskListSearch.Name))
            {
                queryStringParam.Add("name", taskListSearch.Name);
            }
            if (taskListSearch.AssigneeId.HasValue)
            {
                queryStringParam.Add("assigneeId", taskListSearch.AssigneeId.ToString());
            }
            if (taskListSearch.Priority.HasValue)
            {
                queryStringParam.Add("priority", taskListSearch.Priority.ToString());
            }

            string url = QueryHelpers.AddQueryString("/api/tasks/me", queryStringParam);

            PagedList<TaskDto> result = await _httpClient.GetFromJsonAsync<PagedList<TaskDto>>(url);

            return result;
        }

        public async Task<TaskDto> GetTaskDetail(string id)
        {
            var result = await _httpClient.GetFromJsonAsync<TaskDto>($"/api/Tasks/{id}");
            return result;
        }

        public async Task<bool> CreateTask(TaskCreateRequest request)
        {
            var result = await _httpClient.PostAsJsonAsync("/api/Tasks", request);
            return result.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTask(string id, TaskUpdateRequest request)
        {
            var result = await _httpClient.PutAsJsonAsync($"/api/Tasks/{id}", request);
            return result.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTask(string id)
        {
            var result = await _httpClient.DeleteAsync($"/api/Tasks/{id}");
            return result.IsSuccessStatusCode;
        }

        public async Task<bool> AssignTask(string id, AssignTaskRequest request)
        {
            var result = await _httpClient.PutAsJsonAsync($"/api/Tasks/assign/{id}", request);
            return result.IsSuccessStatusCode;
        }
    }
}
