using FixTrack.Enums;
using FixTrack.Models;
using FixTrack.Services.RepairJobDataServices.interfaces;

namespace FixTrack.Services.RepairJobDataServices
{
    public class RepairJobsDataRepository : IRepairJobsDataRepository
    {
        private readonly List<RepairJob> _repairJobs;
        private readonly object _gate = new();
        private int _nextId;
        public RepairJobsDataRepository()
        {
            _repairJobs = new List<RepairJob>
            {
                new RepairJob { Id = 1, CustomerName = "John Doe", CustomerEmail = "john@example.com", DeviceName = "iPhone 12", ProblemDescription="Broken Screen", Status = JobStatus.InProgress, EstimatedCost = 150.00m },
                new RepairJob { Id = 2, CustomerName = "Jane Smith", CustomerEmail = "jane@example.com", DeviceName = "Samsung Galaxy S21", ProblemDescription="Not turning on", Status = JobStatus.ReadyForCollection, EstimatedCost = 200.00m },
                new RepairJob { Id = 3, CustomerName = "Mike Johnson", CustomerEmail = "mike@example.com", DeviceName = "MacBook Pro", ProblemDescription="Flex issue", Status = JobStatus.New, EstimatedCost = 300.00m },
                new RepairJob { Id = 4, CustomerName = "Sarah Williams", CustomerEmail = "sarah@example.com", DeviceName = "iPad Air", ProblemDescription="Battery drain", Status = JobStatus.New, EstimatedCost = 100.00m },
                new RepairJob { Id = 5, CustomerName = "David Brown", CustomerEmail = "david@example.com", DeviceName = "Windows Laptop", ProblemDescription="Keyboard not working", Status = JobStatus.New, EstimatedCost = 150.00m }

            };
            _nextId = _repairJobs.Max(job => job.Id) + 1;
        }
        public RepairJob AddRepairJob(RepairJob repairJob)
        {
            lock (_gate)
            {
                var stored = Copy(repairJob);
                stored.Id = _nextId++;
                _repairJobs.Add(stored);
                return Copy(stored);
            }
        }

        public List<RepairJob> GetAllRepairJobs()
        {
            lock (_gate) return _repairJobs.Select(Copy).ToList();
        }

        public RepairJob? GetRepairJobById(int id)
        {
            lock (_gate)
            {
                var job = _repairJobs.FirstOrDefault(job => job.Id == id);
                return job is null ? null : Copy(job);
            }
        }

        public bool UpdateRepairJob(RepairJob repairJob)
        {
            lock (_gate)
            {
                var index = _repairJobs.FindIndex(job => job.Id == repairJob.Id);
                if (index < 0) return false;
                var replacement = Copy(repairJob);
                replacement.CreatedAt = _repairJobs[index].CreatedAt;
                _repairJobs[index] = replacement;
                return true;
            }
        }

        // Both the list and its mutable jobs are isolated from callers.
        private static RepairJob Copy(RepairJob job) => new()
        {
            Id = job.Id, CustomerName = job.CustomerName, CustomerEmail = job.CustomerEmail,
            DeviceName = job.DeviceName, ProblemDescription = job.ProblemDescription,
            EstimatedCost = job.EstimatedCost, Status = job.Status, CreatedAt = job.CreatedAt
        };
    }
}
