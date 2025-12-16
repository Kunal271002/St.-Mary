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
    public class DeleteModel : PageModel
    {
        private readonly StMary.Data.ApplicationDbContext _context;

        public DeleteModel(StMary.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SchoolEvent SchoolEvent { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var schoolevent = await _context.SchoolEvents.FirstOrDefaultAsync(m => m.Id == id);

            if (schoolevent is not null)
            {
                SchoolEvent = schoolevent;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var schoolevent = await _context.SchoolEvents.FindAsync(id);
            if (schoolevent != null)
            {
                SchoolEvent = schoolevent;
                _context.SchoolEvents.Remove(SchoolEvent);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
