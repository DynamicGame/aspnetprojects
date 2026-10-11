using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PracticeProject.Customvalidator
{
    public class ValidEmailValidatorAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var valueToValidate = value as string;
            if(valueToValidate == null)
            {
                return new ValidationResult("Value cant be null");
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(valueToValidate);
                return ValidationResult.Success;
            }
            catch
            {
                return new ValidationResult(ErrorMessage ?? "Invalid Email");
            }
        }
    }
}
