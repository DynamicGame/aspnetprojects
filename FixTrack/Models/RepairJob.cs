using FixTrack.Enums;

namespace FixTrack.Models;

// Stored data is separate from form input: validated costs are never null here.
public class RepairJob
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string ProblemDescription { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public JobStatus Status { get; set; } = JobStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

