using Microsoft.EntityFrameworkCore;
using StudentCrudEFCO.Models;

namespace StudentCrudEFCO.DL;

public class StudentDL
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public StudentDL(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    // READ all. Include = join with Departments
    public List<Student> GetAll()
    {
        using AppDbContext db = _factory.CreateDbContext();
        return db.Students.Include(s => s.Department).ToList();
    }

    // CREATE
    public void Add(Student student)
    {
        using AppDbContext db = _factory.CreateDbContext();
        db.Students.Add(student);
        db.SaveChanges();
    }

    // UPDATE
    public void Update(Student student)
    {
        using AppDbContext db = _factory.CreateDbContext();
        db.Students.Update(student);
        db.SaveChanges();
    }

    // DELETE
    public void Delete(int id)
    {
        using AppDbContext db = _factory.CreateDbContext();
        Student? student = db.Students.Find(id);

        if (student != null)
        {
            db.Students.Remove(student);
            db.SaveChanges();
        }
    }
}
