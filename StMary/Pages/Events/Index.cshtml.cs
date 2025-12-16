using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StMary.Data;
using StMary.Models;
using StMary.Services;

namespace StMary.Pages.Events
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public PageTitle? PageTitle { get; set; }
        [BindProperty(SupportsGet = true)]
        public IList<SchoolEvent> SchoolEvents { get; set; } = default!;

        private readonly IServiceLayer _service;
        public IndexModel(IServiceLayer service)
        {
            _service = service;
        }
        public async Task OnGetAsync()
        {
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Events", CurrentUrl = "/events" };

            SchoolEvents = await _service.GetDetailedEventsAsync();
        }
    }
}
