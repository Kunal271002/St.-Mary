using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StMary.Models;
using StMary.Services;
using ServiceLayer = StMary.Services.ServiceLayer;

namespace StMary.Pages.Academics.Subjects
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Subject { get; set; }

        [BindProperty(SupportsGet = true)]
        public PageTitle? PageTitle { get; set; }

        [BindProperty(SupportsGet = true)]
        public Article CurrentArticle { get; set; } = default!;

        private readonly IServiceLayer _service;

        public IndexModel(IServiceLayer service)
        {
            _service = service;
            string subject = Subject != null ? Subject.ApplyCase(LetterCasing.Title) : "Subject";
            PageTitle = new PageTitle
            {
                ParentTitle = "St. Mary's English School",
                ParentUrl = "/",
                CurrentTitle = subject,
                CurrentUrl = "/" + subject.ApplyCase(LetterCasing.LowerCase)
            };
        }

        public async Task<IActionResult> OnGetAsync(string? subject)
        {
            PageTitle.CurrentTitle = subject.ApplyCase(LetterCasing.Title);
            CurrentArticle = await _service.GetDetailedSubjectsAsync(subject);            
            return Page();
        }
    }
}
