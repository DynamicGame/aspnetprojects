using System.ComponentModel.DataAnnotations;

namespace FixTrack.Models.Requests;

// Only fields a user may enter belong in this model.
public class CreateRepairRequest
{
    [Required(ErrorMessage = "Please enter a customer name.")]
    public string? CustomerName { get; set; }

    [Required(ErrorMessage = "Please enter a customer email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string? CustomerEmail { get; set; }

    [Required(ErrorMessage = "Please enter a device name.")]
    public string? DeviceName { get; set; }

    [Required(ErrorMessage = "Please enter a problem description.")]
    public string? ProblemDescription { get; set; }

    [Required(ErrorMessage = "Please enter an estimated repair cost.")]
    [Range(typeof(decimal), "0", "79228162514264337593543950335",
        ErrorMessage = "Estimated repair cost must be zero or more.")]
    public decimal? EstimatedCost { get; set; }
}

