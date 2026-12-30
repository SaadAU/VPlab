using Microsoft.Data.SqlClient;

namespace StudentCrud.DL;

// Only job: give a connection. Every DL class calls GetConnection().
public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
