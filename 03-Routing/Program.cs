

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();
Dictionary<int, string> _countries = new Dictionary<int, string>()
{
    [1] = "United State",
    [2] = "Canada",
    [3] = "United Kingdom",
    [4] = "India",
    [5] = "Japan"
};

app.Map("/countries/{countryid:int?}", async httpContext =>
{
    if (httpContext.Request.RouteValues.ContainsKey("countryid"))
    {
        var id = Convert.ToInt32(httpContext.Request.RouteValues["countryid"]);
        var country = GetCountryByID(id);
        if(country != null)
        {
            await httpContext.Response.WriteAsync(GetCountryByID(id));
            return;
        }
        if(id > 100)
        {
            httpContext.Response.StatusCode = 400;
            await httpContext.Response.WriteAsync("The CountryID should be between 1 and 100");
            
            return;
        }
        httpContext.Response.StatusCode = 404;
        await httpContext.Response.WriteAsync("[No Country]");
        
        return;

    }
    else
    {
        await httpContext.Response.WriteAsync(PrintCountries());
    }

});



 string GetCountryByID(int id)
{
    string result = "";
    if (_countries.ContainsKey(id))
    {
        return _countries[id];
    }
    return null;
}

 string PrintCountries()
{

    return string.Join(Environment.NewLine, _countries.Select(x => $"{x.Key}, {x.Value}"));
}

app.Run();
