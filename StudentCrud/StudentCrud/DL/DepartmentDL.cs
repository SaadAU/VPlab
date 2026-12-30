using Microsoft.Data.SqlClient;
using StudentCrud.Models;

namespace StudentCrud.DL;

public class DepartmentDL
{
    private readonly DbHelper _db;

    public DepartmentDL(DbHelper db)
    {
        _db = db;
    }

    // For the dropdown
    public List<Department> GetAll()
    {
        List<Department> departments = new List<Department>();
        string query = "SELECT Id, Name FROM Departments";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            departments.Add(new Department
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString()!
            });
        }

        return departments;
    }

    // LEFT JOIN: every department, even one with no students
    public List<Department> GetStudentCounts()
    {
        List<Department> departments = new List<Department>();
        string query = @"SELECT d.Id, d.Name, COUNT(s.Id) AS StudentCount
                         FROM Departments d
                         LEFT JOIN Students s ON s.DepartmentId = d.Id
                         GROUP BY d.Id, d.Name";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            departments.Add(new Department
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString()!,
                StudentCount = Convert.ToInt32(reader["StudentCount"])
            });
        }

        return departments;
    }
}
