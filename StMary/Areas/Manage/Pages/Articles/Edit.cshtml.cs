using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StMary.Data;
using StMary.Models;
using StMary.Services;

namespace StMary.Areas.Manage.Articles
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly IServiceLayer _service;

        public EditModel(IServiceLayer service)
        {
            _service = service;
        }

        [BindProperty]
        public Article Article { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _service.GetDetailedArticlesAsync((int)id);
            //_context.Article.FirstOrDefaultAsync(m => m.Id == id);

            if (article == null)
            {
                return NotFound();
            }
            Article = article;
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
            try
            {
                await _service.SetArticles(Article);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Log.Error(ex, "Error updating article");
                return NotFound();
            }

            return RedirectToPage("./Index");
        }
    }
}
