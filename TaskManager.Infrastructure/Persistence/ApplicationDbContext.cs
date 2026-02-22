using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Tasks.Entities;

namespace TaskManager.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    // this will create a table in the database for TaskItem entities, and we can use it to query and save tasks
    public DbSet<TaskItem> Tasks { get; set; } // this is the DbSet for our TaskItem entities, it will be used by Entity Framework to perform CRUD operations on the Tasks table in PostgreSQL
}