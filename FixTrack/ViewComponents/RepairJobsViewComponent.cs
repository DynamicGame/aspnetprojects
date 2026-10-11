using FixTrack.Models;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.ViewComponents
{
    public class RepairJobsViewComponent : ViewComponent
    {
        
        public IViewComponentResult Invoke(List<RepairJob> repairJobs)
        {
            return View(repairJobs);
        }
    }
}
