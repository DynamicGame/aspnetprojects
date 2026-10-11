using _02_ModelBinding.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace _02_ModelBinding.Models
{
    public class Book
    {



        //[Display(Name = "Book Id")]
        [IdValidator(5, ErrorMessage = "Book Id must be at least 5")]
        public int Id { get; set; }
    }
}
