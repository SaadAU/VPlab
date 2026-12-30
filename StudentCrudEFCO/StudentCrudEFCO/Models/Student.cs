using System.ComponentModel.DataAnnotations;

namespace StudentCrudEFCO.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = "";

    [Range(15, 60)]
    public int Age { get; set; }

    // Foreign key
    [Range(1, int.MaxValue, ErrorMessage = "Please select a department.")]
    public int DepartmentId { get; set; }

    // Navigation property: each student belongs to one department
    public Department? Department { get; set; }
}
