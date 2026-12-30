using Microsoft.EntityFrameworkCore;
using StudentCrudEFCO.Models;

namespace StudentCrudEFCO.DL;

public class DepartmentDL
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public DepartmentDL(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    // For the dropdown
    public List<Department> GetAll()
    {
        using AppDbContext db = _factory.CreateDbContext();
        return db.Departments.ToList();
    }

    // Departments with their students (a LEFT JOIN), used for counting
    public List<Department> GetAllWithStudents()
    {
        using AppDbContext db = _factory.CreateDbContext();
        return db.Departments.Include(d => d.Students).ToList();
    }
}
