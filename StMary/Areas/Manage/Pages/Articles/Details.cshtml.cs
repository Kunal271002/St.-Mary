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
    public class DetailsModel : PageModel
    {
        private readonly IServiceLayer _service;
        public DetailsModel(IServiceLayer service)
        {
            _service = service;
        }

        public Article Article { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var article = await _service.GetDetailedArticlesAsync((int)id);
            if (article is not null)
            {
                Article = article;
                return Page();
            }
            return NotFound();
        }
    }
}
