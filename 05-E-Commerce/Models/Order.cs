using _05_E_Commerce.CustomValidator;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace _05_E_Commerce.Models
{
    public class Order
    {
        [BindNever]
        public int? OrderNo { get; set; }

        [Required(ErrorMessage = "Order Date is required.")]
        [DataType(DataType.Date)]
        public DateTime? OrderDate { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [InvoicePriceValidator]
        [Display(Name = "Invoice Price")]
        public double InvoicePrice { get; set; }

        [Required(ErrorMessage = "At least one product is required.")]

        public List<Product> Products { get; set; } = new List<Product>();
    }

    public class Product
    {
        public int? ProductCode { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
}
