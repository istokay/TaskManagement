using Microsoft.EntityFrameworkCore;
using TaskManagement.Models;

namespace TaskManagement.Repositories;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }
    public DbSet<TaskItem> TaskItems { get; set; }
}