using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StMary.Models;
using StMary.Models.AdmissionForm;

namespace StMary.Pages.Admissions
{
    [BindProperties(SupportsGet = true)]
    public class IndexModel : PageModel
    {
        
        public PageTitle? PageTitle { get; set; }
        public Article? Article { get; set; }
        public List<AdmissionForm>? AdmissionForms { get; set; }
        public void OnGet()
        {
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Admissions", CurrentUrl = "/admissions" };
            
        }
    }
}
