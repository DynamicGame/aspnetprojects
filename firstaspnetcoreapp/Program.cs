using Microsoft.Extensions.Primitives;

var builder = WebApplication.CreateBuilder(args);


var math = new firstaspnetcoreapp.MathOperationsClass.Math();
var app = builder.Build();

app.Run(async (context) =>
{
    if (context.Request.Path == "/" && context.Request.Method == "GET")
    {
        if (context.Request.Query.ContainsKey("firstnumber") && context.Request.Query.ContainsKey("secondnumber") && context.Request.Query.ContainsKey("operation"))
        {
            var firstNumber = context.Request.Query["firstnumber"];
            var secondNumber = context.Request.Query["secondnumber"];
            var operation = context.Request.Query["operation"];
            var result = math.Operation(firstNumber, secondNumber, operation);

            context.Response.StatusCode = result.StatusCode;
            await context.Response.WriteAsync(result.Result);
            return;
        }
        HandleMissingQueryParameters(context);
    }
});





app.Run();

async void HandleMissingQueryParameters(HttpContext context)
{
    if (!context.Request.Query.ContainsKey("firstnumber"))
    {
        await context.Response.WriteAsync($"{Environment.NewLine}Invalid input for 'firstNumber'");
    }
    if (!context.Request.Query.ContainsKey("seondnumber"))
    {
        await context.Response.WriteAsync($"{Environment.NewLine}Invalid input for 'secondNumber'");
    }
    if (!context.Request.Query.ContainsKey("operation"))
    {
        await context.Response.WriteAsync($"{Environment.NewLine}Invalid input for 'operation'");
    }
}