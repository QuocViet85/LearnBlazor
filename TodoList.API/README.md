* Khi property của class Component thay đổi thì lập tức re render lại Component
* Có thể gán thuộc tính khi gọi Component và chỉ gán được thuộc tính có attribute [Parameters]
* Toast Message: https://github.com/Blazored/Toast
* NavigationManager là đối tượng dùng để chuyển trang, đã có sẵn trong DI của Blazor
* Component được truy cập bằng url của nó thì luôn là lần render đầu nên sẽ luôn chạy OnInitialedAsync()

# Docs:
* Microsoft Docs https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/configuration?view=aspnetcore-10.0
* Blazor University: https://blazor-university.com/

# Giao tiếp giữa các Component
## Component con giao tiếp với Component cha
- Component con khai báo biến EventCallBack<TResult>
- Component cha gọi component con và truyền hàm vào biến EventCallBack<TResult> của Component con
- Component con giao tiếp với component cha bằng cách gọi hàm Component cha truyền vào bằng biến EventCallBack<TResult>

## Component cha giao tiếp với Component con
- Component cha khai báo biến kiểu Component con
- Khi Component cha gọi Component con thì khai báo @ref = "biến kiểu Component con"
- Component cha giao tiếp với Component con bằng biến kiểu Component con

* Package sử dụng Local Storage với Blazor: https://www.nuget.org/packages/Blazored.LocalStorage
* Package quản lý thông tin Auth trên client của Blazor: https://www.nuget.org/packages/Microsoft.AspNetCore.Components.Authorization

## Auth trong Blazor
* Viết code trong class kế thừa AuthenticationStateProvider để lưu thông tin Auth, cần đăng kí class kế thừa AuthenticationStateProvider vào DI để nó hoạt động với vai trò quản lý lưu trữ thông tin Auth
* Component <AuthorizeView> gọi AuthenticationProvider để kiểm tra trạng thái Auth để hiển thị giao diện phù hợp.
* Component <AuthorizeView> chỉ hoạt động khi đặt trong Component <AuthorizeRouteView> (là component kế thừa component <RouteView> mặc định dùng để định tuyến)
* Thông tin Auth có thể lấy được bằng @context.User