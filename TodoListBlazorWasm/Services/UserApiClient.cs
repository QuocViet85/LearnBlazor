using System.Net.Http.Json;
using TodoList.Model;

namespace TodoListBlazorWasm.Services
{
    public class UserApiClient : IUserApiClient
    {
        private HttpClient _httpClient;

        public UserApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<AssigneeDto>> GetAssignees()
        {
            var result = await _httpClient.GetFromJsonAsync<List<AssigneeDto>>("/api/Users");
            return result;
        }
    }
}
