using Microsoft.AspNetCore.Mvc;
using JobPortal.Repositories;
using JobPortal.Models;

namespace JobPortal.Controllers
{
    public class JobController : Controller
    {
        JobRepository repo;

        public JobController(IConfiguration configuration)
        {
            repo = new JobRepository(configuration);
        }

        public IActionResult Index()
        {
            var jobs = repo.GetAllJobs();

            return View(jobs);
        }
        public IActionResult Details(int id)
        {
            var job = repo.GetJobById(id);

            return View(job);
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Job job)
        {
            repo.Create(job);

            return RedirectToAction("Index");
        }
    }
}