using System.ComponentModel.DataAnnotations;

namespace StudentCrud.Models;

// One object = one row of the Students table.
public class Student
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = "";

    [Range(15, 60)]
    public int Age { get; set; }

    // Foreign key column in the Students table
    [Range(1, int.MaxValue, ErrorMessage = "Please select a department.")]
    public int DepartmentId { get; set; }

    // Not a column in Students. Filled by the join query.
    public string DepartmentName { get; set; } = "";
}
