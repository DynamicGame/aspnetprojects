using System.ComponentModel.DataAnnotations;
using System.Text;
using FixTrack.Enums;
using FixTrack.Models.Requests;
using FixTrack.Services.RepairJobDataServices;
using FixTrack.Services.RepairServices;

var repository = new RepairJobsDataRepository();
var service = new RepairService(repository);
var checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAILED: " + name);
    Console.WriteLine("PASS: " + name);
    checks++;
}
CreateRepairRequest Request() => new()
{
    CustomerName = "  Test Customer  ", CustomerEmail = "test@example.com",
    DeviceName = "Test laptop", ProblemDescription = "Not charging", EstimatedCost = 25m
};

var blank = Request();
blank.EstimatedCost = null;
var errors = new List<ValidationResult>();
Check(!Validator.TryValidateObject(blank, new ValidationContext(blank), errors, true)
    && errors.Any(error => error.ErrorMessage == "Please enter an estimated repair cost."),
    "Empty cost uses the custom required message");
try { service.CreateRepairJob(blank); throw new Exception("Invalid create was accepted"); }
catch (ValidationException) { Check(repository.GetAllRepairJobs().Count == 5, "Invalid create does not write data"); }

var created = service.CreateRepairJob(Request());
Check(created.Id == 6 && created.Status == JobStatus.New && created.CustomerName == "Test Customer",
    "Create assigns next ID, forces New, and trims input");
created.CustomerName = "External change";
Check(repository.GetRepairJobById(6)!.CustomerName == "Test Customer", "Returned create result cannot mutate storage");
var snapshot = repository.GetAllRepairJobs();
snapshot[0].CustomerName = "External change";
snapshot.Clear();
Check(repository.GetAllRepairJobs().Count == 6 && repository.GetRepairJobById(1)!.CustomerName == "John Doe",
    "List and job snapshots cannot mutate storage");
var originalDate = repository.GetRepairJobById(6)!.CreatedAt;
var edit = new EditRepairRequest
{
    CustomerName = "Edited Customer", CustomerEmail = "edit@example.com",
    DeviceName = "Test laptop", ProblemDescription = "Battery replaced",
    EstimatedCost = 50m, Status = JobStatus.ReadyForCollection
};
Check(service.UpdateRepairJob(6, edit) && repository.GetRepairJobById(6)!.CreatedAt == originalDate,
    "Edit saves values and preserves creation date");
Check(!service.UpdateRepairJob(999, edit), "Unknown edit returns failure");
edit.Status = (JobStatus)999;
try { service.UpdateRepairJob(6, edit); throw new Exception("Invalid status was accepted"); }
catch (ValidationException) { Check(repository.GetRepairJobById(6)!.Status == JobStatus.ReadyForCollection,
    "Invalid status is rejected without altering the job"); }
service.UpdateRepairJobStatus(1, JobStatus.Cancelled);
Check(service.GetActiveRepairs() == 3, "Cancelled and ready repairs are excluded from active count");

var receipt = Encoding.UTF8.GetString(service.GenerateReceiptContent(repository.GetRepairJobById(6)!));
Check(receipt.Contains("£50.00") && receipt.Contains("Ready for collection")
    && receipt.Contains("edit@example.com") && receipt.Contains("#0006"),
    "UTF-8 receipt includes estimate, readable status, email and job number");

Parallel.For(0, 200, _ => service.CreateRepairJob(Request()));
var jobs = repository.GetAllRepairJobs();
Check(jobs.Count == 206 && jobs.Select(job => job.Id).Distinct().Count() == 206,
    "200 parallel creates keep every job with unique IDs");
Check(service.Search(null).Count == 206 && service.Search("test LAPTOP").Count == 201,
    "Search handles empty input and matches device names without case sensitivity");

Console.WriteLine($"All {checks} checks passed.");

