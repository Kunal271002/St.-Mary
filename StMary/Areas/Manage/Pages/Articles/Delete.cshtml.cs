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
using StMary.Services;

namespace StMary.Areas.Manage.Articles
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly IServiceLayer _service;

        public DeleteModel(IServiceLayer service)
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

            var article = await _service.GetArticles(a=> a.Id==id);

            if (article is not null)
            {
                Article = article.FirstOrDefault();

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

            var result = await _service.RemoveArticleAsync(m => m.Id == id);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToPage("./Index");
        }
    }
}
