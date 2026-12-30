namespace StudentBlazor.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // Not a column. Filled by the COUNT in the join query.
    public int StudentCount { get; set; }
}
