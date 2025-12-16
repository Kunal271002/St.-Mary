using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StMary.Data;
using StMary.Models;
using StMary.Models.AdmissionForm;

namespace StMary.Pages.Admissions
{
    [Authorize]
    public class Admission_FormModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        [BindProperty]
        public PageTitle? PageTitle { get; set; }
        public Admission_FormModel(ApplicationDbContext db)
        {
            _db = db;
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Admission Form", CurrentUrl = "/admissions/admission-form" };
        }
        public void OnGet()
        {
            //User.Identity.Name.Humanize(LetterCasing.Sentence);

        }

        public void OnPostAsync(AdmissionForm f)
        {
            var now = DateTime.Now;
            f.AdmissionDate = now;
            f.CreatedAt = now;

            _db.Add<AdmissionForm>(f);
            _db.SaveChangesAsync();
           
        }
    }
}
