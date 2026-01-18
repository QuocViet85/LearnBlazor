using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoList.Model;

namespace TodoList.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;

        public LoginController(IConfiguration configuration, SignInManager<User> signInManager, UserManager<User> userManager)
        {
            _configuration = configuration;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] TodoList.Model.LoginRequest login)
        {
            var user = await _userManager.FindByNameAsync(login.UserName);

            if (user == null) return BadRequest(new LoginResponse() { Success = false, Error = "Username and password are invalid" });

            var result = await _signInManager.PasswordSignInAsync(login.UserName, login.Password, false, false);

            if (!result.Succeeded) return BadRequest(new LoginResponse() { Success = false, Error = "Username and password are invalid"});

            var claims = new Claim[]
            {
                new Claim(ClaimTypes.Name, login.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            //Mã hóa key của JWT Token rồi sau đó dùng key đã được mã hóa để tạo chữ kí JWT
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSecurityKey"]));

            //Thiết lập thuật toán tạo chữ kí JWT
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiry = DateTime.UtcNow.AddDays(Convert.ToInt32(_configuration["JwtExpiryDays"]));

            var token = new JwtSecurityToken(
                claims: claims,
                expires: expiry,
                signingCredentials: creds);

            return Ok(new LoginResponse() { Success = true, Token = new JwtSecurityTokenHandler().WriteToken(token)});
        }
    }
}
