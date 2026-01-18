using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TodoList.Model;

namespace TodoListBlazorWasm.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _state;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorageService, AuthenticationStateProvider state)
        {
            _httpClient = httpClient;
            _localStorage = localStorageService; 
            _state = state;
        }

        public async Task<LoginResponse> Login(LoginRequest loginRequest)
        {
            HttpResponseMessage result = await _httpClient.PostAsJsonAsync("/api/login", loginRequest);
            string content = await result.Content.ReadAsStringAsync();
            LoginResponse response = JsonSerializer.Deserialize<LoginResponse>(content, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
            if (!result.IsSuccessStatusCode)
            {
                return response;
            }
            await _localStorage.SetItemAsync("authToken", response.Token);

            ((ApiAuthenticationStateProvider)_state).MarkUserAsAuthenticated(loginRequest.UserName);

            //gắn token đăng nhập vào HttpClient để khi dùng HttpClient gửi request thì sẽ gửi kèm token đăng nhập
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", response.Token);

            return response;
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");

            ((ApiAuthenticationStateProvider)_state).MarkUserAsLoggedOut();

            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }
}
