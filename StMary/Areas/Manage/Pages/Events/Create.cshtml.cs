using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StMary.Data;
using StMary.Models;

namespace StMary.Areas.Manage.Pages.Events
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly StMary.Data.ApplicationDbContext _context;

        public CreateModel(StMary.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public SchoolEvent SchoolEvent { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.SchoolEvents.Add(SchoolEvent);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
