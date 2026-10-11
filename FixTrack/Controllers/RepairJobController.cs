using FixTrack.Enums;
using FixTrack.Models.Requests;
using FixTrack.Services.RepairServices.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Controllers;

public class RepairJobController : Controller
{
    private readonly IRepairService _repairService;
    public RepairJobController(IRepairService repairService) => _repairService = repairService;

    [HttpGet("/job-details/{id:int}")]
    public IActionResult Details(int id)
    {
        var job = _repairService.GetRepairJobById(id);
        return job is null ? NotFound() : View(job);
    }

    [HttpGet("/add-repair-job")]
    public IActionResult AddRepairJobForm() => View(new CreateRepairRequest());

    [HttpPost("/add-repair-job")]
    [ValidateAntiForgeryToken]
    public IActionResult AddRepairJob(CreateRepairRequest request)
    {
        if (!ModelState.IsValid) return View("AddRepairJobForm", request);
        var job = _repairService.CreateRepairJob(request);
        return RedirectToAction(nameof(Details), new { id = job.Id });
    }

    [HttpGet("/update-customer-info/{id:int}")]
    public IActionResult UpdateRepairJobForm(int id)
    {
        var job = _repairService.GetRepairJobById(id);
        if (job is null) return NotFound();
        ViewData["RepairId"] = id;
        return View(new EditRepairRequest
        {
            CustomerName = job.CustomerName, CustomerEmail = job.CustomerEmail,
            DeviceName = job.DeviceName, ProblemDescription = job.ProblemDescription,
            EstimatedCost = job.EstimatedCost, Status = job.Status
        });
    }

    [HttpPost("/update/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateRepairJob(int id, EditRepairRequest request)
    {
        if (_repairService.GetRepairJobById(id) is null) return NotFound();
        ViewData["RepairId"] = id;
        if (!ModelState.IsValid) return View("UpdateRepairJobForm", request);
        if (!_repairService.UpdateRepairJob(id, request)) return NotFound();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet("/download-receipt/{id:int}")]
    public IActionResult DownloadReceipt(int id)
    {
        var job = _repairService.GetRepairJobById(id);
        if (job is null) return NotFound();
        // Enforce the same rule as the button, including direct URL requests.
        if (job.Status is not (JobStatus.ReadyForCollection or JobStatus.Collected))
            return BadRequest("Receipts are available when a repair is ready for collection or collected.");
        Response.Headers.CacheControl = "no-store";
        return File(_repairService.GenerateReceiptContent(job), "text/plain; charset=utf-8",
            $"RepairReceipt_{job.Id:D4}.txt");
    }
}

