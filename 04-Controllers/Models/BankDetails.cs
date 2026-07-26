using System.ComponentModel.DataAnnotations;

namespace _04_Controllers.Models
{
    public class BankDetails  
    {
        [Range(minimum: 10, maximum: 10, ErrorMessage = "jdjdj")]
        public int AccountNumber { get; set; }
        public string? accountHolderName { get; set; }

        public int CurrentBalance { get; set; }
    }
}
