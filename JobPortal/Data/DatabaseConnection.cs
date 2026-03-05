using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using JobPortal.Models;
using Microsoft.SqlServer;
using Microsoft.EntityFrameworkCore;
namespace JobPortal.Data
{
    public class DatabaseConnection
    {
        private IConfiguration _configuration;

        public DatabaseConnection(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            SqlConnection con = new SqlConnection(connectionString);

            return con;
        }
    }
}