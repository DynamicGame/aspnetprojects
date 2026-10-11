using System.ComponentModel.DataAnnotations;

namespace PracticeProject.Models
{
    public class User : IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
           yield return new ValidationResult("User is not valid", new[] { nameof(User) });
        }
    }
}
