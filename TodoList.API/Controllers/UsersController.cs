using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using TodoList.API.Repositories;
using TodoList.Model;

namespace TodoList.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private IUserRepository _userRepo;
        public UsersController(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userRepo.GetUserList();
            var assignees = users.Select(u => new AssigneeDto()
            {
                Id = u.Id,
                FullName = u.FirstName + " " + u.LastName
            });
            return Ok(assignees);

        }
    }
}
