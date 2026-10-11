using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using FixTrack.Enums;
using FixTrack.Models;
using FixTrack.Models.Requests;
using FixTrack.Services.RepairJobDataServices.interfaces;
using FixTrack.Services.RepairServices.interfaces;

namespace FixTrack.Services.RepairServices;

public class RepairService : IRepairService
{
    private readonly IRepairJobsDataRepository _repository;

    public RepairService(IRepairJobsDataRepository repository) => _repository = repository;

    public List<RepairJob> GetAllRepairJobs() => _repository.GetAllRepairJobs();
    public RepairJob? GetRepairJobById(int id) => _repository.GetRepairJobById(id);

    public RepairJob CreateRepairJob(CreateRepairRequest request)
    {
        ValidateRequest(request);
        return _repository.AddRepairJob(new RepairJob
        {
            CustomerName = request.CustomerName!.Trim(),
            CustomerEmail = request.CustomerEmail!.Trim(),
            DeviceName = request.DeviceName!.Trim(),
            ProblemDescription = request.ProblemDescription!.Trim(),
            EstimatedCost = request.EstimatedCost!.Value,
            Status = JobStatus.New,
            CreatedAt = DateTime.Now
        });
    }

    public bool UpdateRepairJob(int id, EditRepairRequest request)
    {
        ValidateRequest(request);
        var existing = _repository.GetRepairJobById(id);
        if (existing is null) return false;

        // Edit only the allowed fields; preserve the original ID and creation date.
        existing.CustomerName = request.CustomerName!.Trim();
        existing.CustomerEmail = request.CustomerEmail!.Trim();
        existing.DeviceName = request.DeviceName!.Trim();
        existing.ProblemDescription = request.ProblemDescription!.Trim();
        existing.EstimatedCost = request.EstimatedCost!.Value;
        existing.Status = request.Status;
        return _repository.UpdateRepairJob(existing);
    }

    public List<RepairJob> Search(string? searchTerm)
    {
        var jobs = _repository.GetAllRepairJobs();
        if (string.IsNullOrWhiteSpace(searchTerm)) return jobs;
        var term = searchTerm.Trim();
        return jobs.Where(job => job.CustomerName.Contains(term, StringComparison.OrdinalIgnoreCase)
            || job.DeviceName.Contains(term, StringComparison.OrdinalIgnoreCase)
            || job.ProblemDescription.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<RepairJob> Filter(JobStatus filterKey) =>
        _repository.GetAllRepairJobs().Where(job => job.Status == filterKey).ToList();

    public bool UpdateRepairJobStatus(int repairJobId, JobStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus)) throw new ArgumentOutOfRangeException(nameof(newStatus));
        var job = _repository.GetRepairJobById(repairJobId);
        if (job is null) return false;
        job.Status = newStatus;
        return _repository.UpdateRepairJob(job);
    }

    public int GetActiveRepairs() => _repository.GetAllRepairJobs()
        .Count(job => job.Status is JobStatus.New or JobStatus.InProgress);

    public int GetReadyForCollection() => _repository.GetAllRepairJobs()
        .Count(job => job.Status == JobStatus.ReadyForCollection);

    public byte[] GenerateReceiptContent(RepairJob job)
    {
        var status = job.Status switch
        {
            JobStatus.InProgress => "In progress",
            JobStatus.ReadyForCollection => "Ready for collection",
            _ => job.Status.ToString()
        };
        var receipt = new StringBuilder()
            .AppendLine("FixTrack - Repair job receipt")
            .AppendLine($"Job: #{job.Id:D4}")
            .AppendLine($"Customer: {job.CustomerName}")
            .AppendLine($"Email: {job.CustomerEmail}")
            .AppendLine($"Device: {job.DeviceName}")
            .AppendLine($"Problem: {job.ProblemDescription}")
            .AppendLine($"Status: {status}")
            .AppendLine($"Created: {job.CreatedAt:dd MMM yyyy, HH:mm}")
            .AppendLine($"Estimated cost: {job.EstimatedCost.ToString("C", CultureInfo.GetCultureInfo("en-GB"))}")
            .AppendLine()
            .AppendLine("This is a repair estimate, not confirmation of payment.")
            .ToString();
        return Encoding.UTF8.GetBytes(receipt);
    }

    private static void ValidateRequest(CreateRepairRequest request) =>
        Validator.ValidateObject(request, new ValidationContext(request), validateAllProperties: true);
}

