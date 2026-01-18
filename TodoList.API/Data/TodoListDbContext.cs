using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class TodoListDbContext : IdentityDbContext<User, Role, Guid>
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options) : base(options)
    {}

    public DbSet<Entities.Task> Tasks {set; get;}

    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        base.OnModelCreating(modelBuilder);
    }
}