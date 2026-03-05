using System.Data.SqlClient;
using JobPortal.Models;
using JobPortal.Data;
using Microsoft.Extensions.Configuration;

namespace JobPortal.Repositories
{
    public class JobRepository
    {
        DatabaseConnection db;

        public JobRepository(IConfiguration configuration)
        {
            db = new DatabaseConnection(configuration);
        }

        public List<Job> GetAllJobs()
        {
            List<Job> jobs = new List<Job>();

            SqlConnection con = db.GetConnection();

            string query = "SELECT * FROM Jobs WHERE IsApproved=1";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Job job = new Job();

                job.Id = Convert.ToInt32(dr["Id"]);
                job.Title = dr["Title"].ToString();
                job.Location = dr["Location"].ToString();
                job.Salary = Convert.ToInt32(dr["Salary"]);

                jobs.Add(job);
            }

            con.Close();

            return jobs;
        }


        public Job GetJobById(int id)
        {
            Job job = null;

            SqlConnection con = db.GetConnection();

            string query = "SELECT * FROM Jobs WHERE Id=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                job = new Job();

                job.Id = Convert.ToInt32(dr["Id"]);
                job.Title = dr["Title"].ToString();
                job.Description = dr["Description"].ToString();
                job.Location = dr["Location"].ToString();
                job.Salary = Convert.ToInt32(dr["Salary"]);
            }

            con.Close();

            return job;
        }


        public void Create(Job job)
        {
            SqlConnection con = db.GetConnection();

            string query = "INSERT INTO Jobs (Title,Description,Location,Salary,CompanyId,IsApproved,CreatedDate) VALUES (@title,@desc,@loc,@salary,@company,0,GETDATE())";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@title", job.Title);
            cmd.Parameters.AddWithValue("@desc", job.Description);
            cmd.Parameters.AddWithValue("@loc", job.Location);
            cmd.Parameters.AddWithValue("@salary", job.Salary);
            cmd.Parameters.AddWithValue("@company", job.CompanyId);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();
        }


        public List<Job> GetPendingJobs()
        {
            List<Job> jobs = new List<Job>();

            SqlConnection con = db.GetConnection();

            string query = "SELECT * FROM Jobs WHERE IsApproved=0";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Job job = new Job();

                job.Id = Convert.ToInt32(dr["Id"]);
                job.Title = dr["Title"].ToString();
                job.Location = dr["Location"].ToString();
                job.Salary = Convert.ToInt32(dr["Salary"]);

                jobs.Add(job);
            }

            con.Close();

            return jobs;
        }


        public void ApproveJob(int id)
        {
            SqlConnection con = db.GetConnection();

            string query = "UPDATE Jobs SET IsApproved=1 WHERE Id=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();
        }

    }
}