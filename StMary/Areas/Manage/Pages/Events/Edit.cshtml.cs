using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StMary.Data;
using StMary.Models;

namespace StMary.Areas.Manage.Pages.Events
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly StMary.Data.ApplicationDbContext _context;

        public EditModel(StMary.Data.ApplicationDbContext context)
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

            var schoolevent =  await _context.SchoolEvents.FirstOrDefaultAsync(m => m.Id == id);
            if (schoolevent == null)
            {
                return NotFound();
            }
            SchoolEvent = schoolevent;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(SchoolEvent).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SchoolEventExists(SchoolEvent.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool SchoolEventExists(int id)
        {
            return _context.SchoolEvents.Any(e => e.Id == id);
        }
    }
}
