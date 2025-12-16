using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StMary.Data;
using StMary.Models;
using StMary.Services;

namespace StMary.Pages.Events
{
    public class DetailsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public PageTitle? PageTitle { get; set; }
        [BindProperty(SupportsGet = true)]
        public SchoolEvent? SchoolEvents { get; set; }
        private readonly IServiceLayer _service;
        public DetailsModel(IServiceLayer service)
        {
            _service = service;
        }
        public async Task OnGetAsync(int EventName)
        {
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Details", CurrentUrl = "/details" };
            SchoolEvents = await _service.GetDetailedEventsAsync(EventName); 
        }
    }
}
