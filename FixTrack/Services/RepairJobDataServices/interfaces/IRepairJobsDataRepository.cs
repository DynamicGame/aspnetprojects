using FixTrack.Models;

namespace FixTrack.Services.RepairJobDataServices.interfaces;

public interface IRepairJobsDataRepository
{
    RepairJob AddRepairJob(RepairJob repairJob);
    List<RepairJob> GetAllRepairJobs();
    RepairJob? GetRepairJobById(int id);
    bool UpdateRepairJob(RepairJob repairJob);
}

