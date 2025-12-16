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
using StMary.Services;

namespace StMary.Areas.Manage.Articles
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly IServiceLayer _service;

        public CreateModel(IServiceLayer service)
        {
            _service = service;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Article Article { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            
            await _service.SetArticles(Article);

            return RedirectToPage("./Index");
        }
    }
}
