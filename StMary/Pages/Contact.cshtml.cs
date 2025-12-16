using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit;
using NETCore.MailKit.Core;
using StMary.Models;
using StMary.Services;
using PageTitle = StMary.Models.PageTitle;
namespace StMary.Pages
{
    public class ContactModel : PageModel
    {
        IMailService Mail_Service = null;

        [BindProperty]
        public PageTitle? PageTitle { get; set; }
        public ContactModel(IMailService _MailService)
        {
            Mail_Service = _MailService;
            PageTitle = new PageTitle { ParentTitle = "St. Mary's English School", ParentUrl = "/", CurrentTitle = "Contact Us", CurrentUrl = "/contact" };
        }

        public void OnGet()
        {

        }

        public async Task OnPostAsync(string name, string email, string phone, string service, string message)
        {
            await Task.Run(() => Mail_Service.ReceiveMail(new MailData
            {
                RecipientEmailId = email,                
                RecipientName = name,
                EmailSubjectLine = $"About {service}: Enquiry by {name} Phone: ({phone})",
                EmailMessageBody = $"{message}"
            }));
        }
    }
}
