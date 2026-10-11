using FixTrack.Enums;
using FixTrack.Services.RepairServices.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepairService _repairService;

        public HomeController(IRepairService repairService)
        {
            _repairService = repairService;
        }

        [HttpGet]
        [Route("/")]
        [Route("/repairs")]
        public IActionResult Index(string? searchTerm, string? status)
        {
            var allJobs = _repairService.GetAllRepairJobs();
            var jobs = string.IsNullOrWhiteSpace(searchTerm)
                ? allJobs
                : _repairService.Search(searchTerm.Trim());

            // Summary cards always describe the whole shop, even when the list is filtered.
            ViewBag.TotalJobs = allJobs.Count;
            ViewBag.ActiveRepairs = allJobs.Count(job => job.Status is JobStatus.New or JobStatus.InProgress);
            ViewBag.ReadyForCollection = allJobs.Count(job => job.Status == JobStatus.ReadyForCollection);
            ViewBag.SearchTerm = searchTerm?.Trim();
            ViewBag.SelectedStatus = "allStatuses";

            if (Enum.TryParse<JobStatus>(status, out var jobStatus) && Enum.IsDefined(jobStatus))
            {
                jobs = jobs.Where(job => job.Status == jobStatus).ToList();
                ViewBag.SelectedStatus = jobStatus.ToString();
            }

            return View("Index", jobs);
        }

        // Keep existing links working while the main list now supports both filters.
        [HttpGet("/search")]
        public IActionResult Search(string? searchTerm) => Index(searchTerm, null);

        [HttpGet("/searchByStatus")]
        public IActionResult SearchByStatus(string? status) => Index(null, status);
    }
}


