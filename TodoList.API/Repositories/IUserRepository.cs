using Entities;
using TodoList.Model;

namespace TodoList.API.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUserList();
    }
}
