using Microsoft.AspNetCore.Mvc;

namespace MyWebSite.ViewComponents
{
    public class CountriesViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult>  InvokeAsync(IEnumerable<string> Countries)
        {
            return View(Countries);
        }
    }
}
