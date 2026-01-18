using Blazored.LocalStorage;
using Blazored.Toast;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.Http.Headers;
using TodoListBlazorWasm.Services;

namespace TodoListBlazorWasm
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddBlazoredToast();
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["BackEndApiUrl"]) });
            builder.Services.AddTransient<ITaskApiClient, TaskApiClient>();
            builder.Services.AddTransient<IUserApiClient, UserApiClient>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddAuthorizationCore(); //sử dụng Authorization Core để dùng được Authorization View phục vụ hiển thị giao diện phù hợp với trạng thái đăng nhập
            builder.Services.AddBlazoredLocalStorage(); //sử dụng Local Storage
            builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>(); //service quản lý trạng thái

            var app = builder.Build();

            IServiceProvider serviceProvider = app.Services;

            using (IServiceScope scope = serviceProvider.CreateScope())
            {
                ILocalStorageService _localStorage = scope.ServiceProvider.GetRequiredService<ILocalStorageService>();
                string token = await _localStorage.GetItemAsync<string>("authToken");
                if (!string.IsNullOrEmpty(token))
                {
                    HttpClient _httpClient = scope.ServiceProvider.GetRequiredService<HttpClient>();
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }

            await app.RunAsync();
        }
    }
}
