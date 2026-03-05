using System;

namespace JobPortal.Models
{
    public class Job
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Location { get; set; }

        public int Salary { get; set; }

        public int CompanyId { get; set; }

        public bool IsApproved { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}