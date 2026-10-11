using FixTrack.Enums;
using FixTrack.Models;
using FixTrack.Models.Requests;

namespace FixTrack.Services.RepairServices.interfaces;

public interface IRepairService
{
    List<RepairJob> GetAllRepairJobs();
    RepairJob? GetRepairJobById(int id);
    List<RepairJob> Search(string? searchTerm);
    List<RepairJob> Filter(JobStatus filterKey);
    RepairJob CreateRepairJob(CreateRepairRequest request);
    bool UpdateRepairJob(int id, EditRepairRequest request);
    bool UpdateRepairJobStatus(int repairJobId, JobStatus newStatus);
    int GetActiveRepairs();
    int GetReadyForCollection();
    byte[] GenerateReceiptContent(RepairJob repairJob);
}

