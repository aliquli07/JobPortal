using System;

namespace JobPortal.Models
{
    public class Application
    {
        public int Id { get; set; }

        public int JobId { get; set; }

        public int UserId { get; set; }

        public DateTime ApplyDate { get; set; }
    }
}