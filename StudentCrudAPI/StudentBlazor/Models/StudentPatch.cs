using System.ComponentModel.DataAnnotations;

namespace StudentBlazor.Models;

// Body of a PATCH request. A null property means "do not change it".
public class StudentPatch
{
    [StringLength(50, MinimumLength = 1)]
    public string? Name { get; set; }

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    [Range(15, 60)]
    public int? Age { get; set; }

    [Range(1, int.MaxValue)]
    public int? DepartmentId { get; set; }
}
