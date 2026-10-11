using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using PracticeProject.Customvalidator;
namespace PracticeProject.Models
{
    public class Student
    {
        [Required(ErrorMessage ="Not given")]
        [Display(Name = "Student Id")]
        public int Id { get; set; }
        [StringLength(100,MinimumLength = 10, ErrorMessage = "dhhd")]
         public string? Name { get; set; }

        [ValidEmailValidator]
        public string? Email { get; set; }
    }
}
