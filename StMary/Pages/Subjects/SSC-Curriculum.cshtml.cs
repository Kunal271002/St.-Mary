using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StMary.Models;

namespace StMary.Pages.Subjects
{
    [BindProperties(SupportsGet = true)]
    public class SSC_CurriculumModel : PageModel
    {
       
        public PageTitle? PageTitle { get; set; }

        public Article Article;

        public void OnGet()
        {
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "SSC Curriculum", CurrentUrl = "/ssc-curriculum" };
            Article = new Article
            {
                Title = "SSC Curriculum"
            };
        }
    }
}
