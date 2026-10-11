using FixTrack.Enums;
using System.ComponentModel.DataAnnotations;

namespace FixTrack.Models.Requests;

public class EditRepairRequest : CreateRepairRequest
{
    [EnumDataType(typeof(JobStatus), ErrorMessage = "Please select a valid repair status.")]
    public JobStatus Status { get; set; }
}

