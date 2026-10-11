using _05_E_Commerce.Models;
using Microsoft.Extensions.Validation;
using System.ComponentModel.DataAnnotations;

namespace _05_E_Commerce.CustomValidator
{
    public class InvoicePriceValidatorAttribute : ValidationAttribute
    {
        public string DefaultErrorMessage { get; set; } = "Invoice Price should be equal to the total cost of all products (i.e. {0}) in the order.";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                var otherProperty = validationContext.ObjectType.GetProperty(nameof(Order.Products));
                var invoicePrice = (double)value;
                if (otherProperty != null)
                {
                    var products = (List<Product>?)otherProperty.GetValue(validationContext.ObjectInstance);

                    double totalPrice = 0;
                    foreach (var product in products)
                    {
                        totalPrice += product.Price * product.Quantity;

                    }

                    if (totalPrice > 0)
                    {
                        if (totalPrice == invoicePrice)
                        {
                            return ValidationResult.Success;

                        }
                        return new ValidationResult(string.Format(ErrorMessage ?? DefaultErrorMessage, totalPrice));

                    }
                    else
                    {
                        return new ValidationResult("No products found to validate invoice price");
                    }


                }
                return null;
            }
            return null;
        }
    }
}