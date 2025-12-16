using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StMary.Models;

namespace StMary.Pages.Facilities
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public PageTitle? PageTitle { get; set; }
        public void OnGet()
        {
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Facilities", CurrentUrl = "/facilities" };
        }
    }
}
