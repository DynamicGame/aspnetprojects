using _05_E_Commerce.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace _05_E_Commerce.CustomModelBinders
{
    public class OrderModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var random = new Random().Next(1 , 99999 +1);
            var order = new Order();
            order.OrderNo = random;
            var keys = bindingContext.ValueProvider
    .GetValue(bindingContext.ModelName)
    .Values;

            if (bindingContext.ValueProvider.GetValue("OrderDate").Length > 0)
            {
                order.OrderDate = DateTime.Parse(bindingContext.ValueProvider.GetValue("OrderDate").FirstValue!);
            }
            if (bindingContext.ValueProvider.GetValue("invoiceprice").Length > 0)
            {
                order.InvoicePrice = double.Parse(bindingContext.ValueProvider.GetValue("invoiceprice").FirstValue!);
            }
            if (bindingContext.ValueProvider.GetValue(bindingContext.ModelName).Length > 0)
            {
                var products = bindingContext.ValueProvider.GetValue("products").FirstValue!;
            }

            bindingContext.Result = ModelBindingResult.Success(order);

            return Task.CompletedTask;
        }
    }
}
