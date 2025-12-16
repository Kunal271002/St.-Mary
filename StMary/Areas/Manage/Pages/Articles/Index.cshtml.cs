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
    public class IndexModel : PageModel
    {
        private readonly IServiceLayer _service;

        public IndexModel(IServiceLayer service)
        {
            _service = service;
        }

        public IList<Article> Article { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Article = _service.GetContents((int)ContentType.Article);
        }
    }
}
