using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StMary.Models;

namespace StMary.Pages.Resources
{
    public class Exam_SchedulesModel : PageModel
    {
        [BindProperty]
        public PageTitle? PageTitle { get; set; }
        public void OnGet()
        {
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Exam Schedules", CurrentUrl = "/exam-schedules" };
        }
    }
}
