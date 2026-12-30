using Microsoft.EntityFrameworkCore;
using StudentCrudEFCO.Models;

namespace StudentCrudEFCO.DL;

// Represents the database. Each DbSet is one table.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Department> Departments { get; set; }

    // Starting data, inserted by the migration
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Computer Science" },
            new Department { Id = 2, Name = "Software Engineering" },
            new Department { Id = 3, Name = "Information Technology" });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Ali Khan", Email = "ali@example.com", Age = 21, DepartmentId = 1 },
            new Student { Id = 2, Name = "Sara Ahmed", Email = "sara@example.com", Age = 22, DepartmentId = 2 });
    }
}
