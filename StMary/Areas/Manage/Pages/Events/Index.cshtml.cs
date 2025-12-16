using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StMary.Data;
using StMary.Models;

namespace StMary.Areas.Manage.Pages.Events
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly StMary.Data.ApplicationDbContext _context;

        public IndexModel(StMary.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<SchoolEvent> SchoolEvent { get;set; } = default!;

        public async Task OnGetAsync()
        {
            SchoolEvent = await _context.SchoolEvents.ToListAsync();
        }
    }
}
