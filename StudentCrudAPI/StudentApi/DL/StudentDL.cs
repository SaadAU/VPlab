using Microsoft.Data.SqlClient;
using StudentApi.Models;

namespace StudentApi.DL;

public class StudentDL
{
    private readonly DbHelper _db;

    public StudentDL(DbHelper db)
    {
        _db = db;
    }

    // READ all
    public List<Student> GetAll()
    {
        List<Student> students = new List<Student>();

        // INNER JOIN: each student with their department name
        string query = @"SELECT s.Id, s.Name, s.Email, s.Age, s.DepartmentId, d.Name AS DepartmentName
                         FROM Students s
                         INNER JOIN Departments d ON s.DepartmentId = d.Id";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            students.Add(new Student
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString()!,
                Email = reader["Email"].ToString()!,
                Age = Convert.ToInt32(reader["Age"]),
                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                DepartmentName = reader["DepartmentName"].ToString()!
            });
        }

        return students;
    }

    // READ one
    public Student? GetById(int id)
    {
        string query = @"SELECT s.Id, s.Name, s.Email, s.Age, s.DepartmentId, d.Name AS DepartmentName
                         FROM Students s
                         INNER JOIN Departments d ON s.DepartmentId = d.Id
                         WHERE s.Id = @Id";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@Id", id);
        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new Student
        {
            Id = Convert.ToInt32(reader["Id"]),
            Name = reader["Name"].ToString()!,
            Email = reader["Email"].ToString()!,
            Age = Convert.ToInt32(reader["Age"]),
            DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
            DepartmentName = reader["DepartmentName"].ToString()
        };
    }

    // CREATE
    public void Add(Student student)
    {
        string query = "INSERT INTO Students (Name, Email, Age, DepartmentId) VALUES (@Name, @Email, @Age, @DepartmentId)";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@Name", student.Name);
        cmd.Parameters.AddWithValue("@Email", student.Email);
        cmd.Parameters.AddWithValue("@Age", student.Age);
        cmd.Parameters.AddWithValue("@DepartmentId", student.DepartmentId);

        con.Open();
        cmd.ExecuteNonQuery();
    }

    // UPDATE
    public void Update(Student student)
    {
        string query = "UPDATE Students SET Name = @Name, Email = @Email, Age = @Age, DepartmentId = @DepartmentId WHERE Id = @Id";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@Id", student.Id);
        cmd.Parameters.AddWithValue("@Name", student.Name);
        cmd.Parameters.AddWithValue("@Email", student.Email);
        cmd.Parameters.AddWithValue("@Age", student.Age);
        cmd.Parameters.AddWithValue("@DepartmentId", student.DepartmentId);

        con.Open();
        cmd.ExecuteNonQuery();
    }

    // DELETE
    public void Delete(int id)
    {
        string query = "DELETE FROM Students WHERE Id = @Id";

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@Id", id);

        con.Open();
        cmd.ExecuteNonQuery();
    }
}
