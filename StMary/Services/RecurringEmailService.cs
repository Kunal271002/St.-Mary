using ClosedXML.Excel;
using Hangfire;
using StMary.Data;
using StMary.Models;
using Microsoft.AspNetCore.Hosting;

namespace StMary.Services
{
    public interface IRecurringEmailService
    {
        Task<string> SetupDailyEmailDispatch(string? email, string time);
        Task<string> SetupDailyEmailDispatch(string[] email, string time);
    }

    /// <summary>
    /// Given an email, read the AdmissionForms from the db and send it to the specified email daily
    /// </summary>
    public class RecurringEmailService : IRecurringEmailService
    {
        public string EmailAddress { get; set; }
        private string[] _DefaultEmailAddress { get; }
        public TimeOnly timeOnly { get; set; }
        public string Time { get; set; }
        private IMailService _email;
        private readonly ApplicationDbContext _db;
        private IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public RecurringEmailService(ApplicationDbContext db, IMailService email, IWebHostEnvironment environment, IConfiguration configuration)
        {
            _db = db;
            _email = email;
            _environment = environment;
            _configuration = configuration;
            _DefaultEmailAddress = new string[] { configuration["EmailServiceSettings:EmailId"].ToLower() };
        }

        public async Task<string> SetupDailyEmailDispatch(string? email, string time)
        {
            string[] emailList = email == null ? _DefaultEmailAddress : new string[] { email };
            return await SetupDailyEmailDispatch(emailList, time);
        }

        public async Task<string> SetupDailyEmailDispatch(string[] emailList, string time)
        {
            if (time != null && DateTime.TryParse(time, out DateTime timeOfDay))
            {
                timeOnly = new TimeOnly(timeOfDay.Hour, timeOfDay.Minute);
            }
            await Task.Run(() => RecurringJob.AddOrUpdate("EmailAdmissionForms_Daily", () => DailyDispatch(emailList), Cron.Daily(timeOnly.Hour, timeOnly.Minute)));
            return "Scheduled";
        }


        public async Task<string> DailyDispatch(string[] email)
        {
            var records = _db.AdmissionsFormView.ToList();
            string dated;
            string[] fileNames;
            GenerateFileDetails(out dated, out fileNames);

            CreateExcelFile(records, fileNames, _environment);

            foreach (var item in email)
            {
                await _email.SendAsync(new MailData
                {
                    EmailAttachments = fileNames,
                    RecipientEmailId = item,
                    RecipientName = item,
                    EmailSubjectLine = $"Admission Forms for today {dated}",
                    EmailMessageBody = $"Please find attached the admission forms that were submitted yesterday {dated}."
                });
            }
            return "Success";
        }

        private void GenerateFileDetails(out string dated, out string[] fileNames)
        {            
            dated = DateTime.Today.ToString("dd-MMM-yyyy").Replace("/", "_").Replace("\\", "_");
            string appPath = Path.Combine(this._environment.WebRootPath, "ExcelDownloads");
            fileNames = new string[] { Path.Combine(appPath, $"admissions_{dated}.xlsx") };
        }

        private static void CreateExcelFile(List<Models.AdmissionForm.AdmissionFormView> records, string[] fileName, IWebHostEnvironment environment)
        {
            string appPath = Path.Combine(environment.WebRootPath, "ExcelDownloads");
            if (!Directory.Exists(appPath))
            {
                Directory.CreateDirectory(appPath);
            }
            string filePath = Path.Combine(appPath, fileName[0]);
            string template = Path.Combine(appPath, "ADMISSIONS_FORM.xlsx"); 
            var wb = new XLWorkbook(template);
            wb.Worksheets.TryGetWorksheet("Sheet1",out IXLWorksheet ws);
            ws.Tables.TryGetTable("Admissions", out IXLTable table);
            
            
            table.CellsUsed(XLCellsUsedOptions.Contents).Clear(XLClearOptions.Contents);
            table.ReplaceData(records);
            //table.AppendData(records);            
            wb.SaveAs(filePath);            
        }


    }
}
