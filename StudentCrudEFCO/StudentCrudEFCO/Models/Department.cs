using System.ComponentModel.DataAnnotations;

namespace StudentCrudEFCO.Models;

public class Department
{
    public int Id { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = "";

    // Navigation property: one department has many students
    public List<Student> Students { get; set; } = new();
}
