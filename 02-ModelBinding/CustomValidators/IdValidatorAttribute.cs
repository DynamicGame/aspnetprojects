using _02_ModelBinding.Models;
using System.ComponentModel.DataAnnotations;

namespace _02_ModelBinding.CustomValidators
{
    public class IdValidatorAttribute : ValidationAttribute
    {
        public int MinId { get; set; } 

        public IdValidatorAttribute(int minId)
        {
            MinId = minId;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value != null)
            {
                var id = (int)value;
                if (id < MinId)
                {
                    
                    var test = (Book)validationContext.ObjectInstance;


                    //   return new ValidationResult(ErrorMessage ?? $"{nameof(Id)} must be at least {MinId}");
                }
            }
        return ValidationResult.Success;
        }
    }
}
