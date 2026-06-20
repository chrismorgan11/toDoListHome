using Microsoft.EntityFrameworkCore;
using ToDoListHome.Models;

namespace ToDoListHome.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>()
            .Property(t => t.Status)
            .HasConversion<string>();
    }
}
