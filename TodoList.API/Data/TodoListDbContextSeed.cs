using Entities;
using Microsoft.AspNetCore.Identity;

namespace Data;

public static class TodoListDbContextSeed
{
    public static readonly IPasswordHasher<User> _passwordHasher = new PasswordHasher<User>(); 
    public static async System.Threading.Tasks.Task SeedAsync(TodoListDbContext context)
    {
        if (!context.Tasks.Any())
        {
            for (int i = 0; i < 1000; i++)
            {
                context.Tasks.Add(new Entities.Task()
                {
                    Id = Guid.NewGuid(),
                    Name = "Same Task " + i,
                    CreatedDate = DateTime.Now,
                    Priority = Enum.Priority.High,
                    Status = Enum.Status.Open
                });
                User user = new User();
                if (i == 0)
                {
                    user.UserName = "admin";
                    user.Email = "admin";
                    user.NormalizedUserName = "ADMIN";
                    user.NormalizedEmail = "ADMIN@gmail.com";
                    user.FirstName = "Mr";  
                    user.LastName = "admin";
                }
                else
                {
                    user.UserName = "User" + i;
                    user.Email = $"user{i}@gmail.com";
                    user.NormalizedUserName = "USER" + i;
                    user.NormalizedEmail = $"USER{i}@gmail.com";
                    user.FirstName = "Mr";
                    user.LastName = "user " + i;
                }
                
                user.Id = Guid.NewGuid();
                user.SecurityStamp = Guid.NewGuid().ToString();
                user.PhoneNumber = "012345678";

                user.PasswordHash = _passwordHasher.HashPassword(user, "12345678");
                context.Users.Add(user);
            }
            await context.SaveChangesAsync();
        }
    }
}