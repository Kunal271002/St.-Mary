using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using StMary.Data;
using StMary.Models;
using StMary.Services;
using System.Globalization;
using System.Text.Json;

namespace StMary.Manage.Pages
{
    [Authorize]
    [BindProperties(SupportsGet = true)]
    public class EmailServicesPageModel : PageModel
    {

        public string EmailAddress { get; set; }
        public string Time { get; set; }
        private readonly IRecurringEmailService _recurringEmailService;
        public EmailServicesPageModel(IRecurringEmailService recurringEmailService)
        {
            _recurringEmailService = recurringEmailService;
        }
        public void OnGet() { }
        public async Task OnPost(string emailAddress, string time)
        {   
            var emailObjects = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(emailAddress);
            // Extract the "value" properties into a string array
            string[] emailValues = emailObjects?.Select(obj => obj["value"]).ToArray();
            await _recurringEmailService.SetupDailyEmailDispatch(emailValues, time);
        }
    }
}
