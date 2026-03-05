using System.Data.SqlClient;
using JobPortal.Models;
using JobPortal.Data;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
namespace JobPortal.Repositories
{
    public class UserRepository
    {
        DatabaseConnection db;

        public UserRepository(IConfiguration configuration)
        {
            db = new DatabaseConnection(configuration);
        }

        [Obsolete]
        public void Register(User user)
        {
            SqlConnection con = db.GetConnection();

            string query = "INSERT INTO Users(Name,Email,Password,UserType) VALUES(@name,@email,@pass,@type)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", user.Name);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@pass", user.Password);
            cmd.Parameters.AddWithValue("@type", user.UserType);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();
        }


        public User Login(string email, string password)
        {
            SqlConnection con = db.GetConnection();

            string query = "SELECT * FROM Users WHERE Email=@email AND Password=@pass";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@pass", password);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            User user = null;

            if (dr.Read())
            {
                user = new User();

                user.Id = Convert.ToInt32(dr["Id"]);
                user.Name = dr["Name"].ToString();
                user.Email = dr["Email"].ToString();
                user.UserType = dr["UserType"].ToString();
            }

            con.Close();

            return user;
        }
    }
}